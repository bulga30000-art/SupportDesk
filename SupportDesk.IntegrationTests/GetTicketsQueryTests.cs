using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using SupportDesk.Application.Tickets.Queries.GetAll;
using SupportDesk.Domain.Entities;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;
using SupportDesk.Infrastructure.Persistence;   // عدّل حسب namespace الـ AppDbContext

namespace SupportDesk.IntegrationTests;

public class GetTicketsQueryTests
{
    private static readonly TimeProvider Clock = TimeProvider.System;
    private static readonly Actor Agent = new(Guid.NewGuid(), UserRole.SupportAgent);

    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("SUPPORTDESK_TEST_CONNECTION")
        ?? throw new InvalidOperationException("Set SUPPORTDESK_TEST_CONNECTION (use a separate test database).");

    private static AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options);

    private static async Task<Guid> SeedCategoryAsync()
    {
        await using var db = NewContext();
        await db.Database.MigrateAsync();

        var department = new Department($"Dept {Guid.NewGuid()}");
        var category = new Category("Hardware", department.Id);
        db.Departments.Add(department);
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category.Id;
    }

    private static async Task SeedTicketAsync(
        Guid categoryId, string title,
        TimeProvider? clock = null, TimeSpan? resolution = null, Action<Ticket>? configure = null)
    {
        await using var db = NewContext();
        var ticket = new Ticket(title, "Description", categoryId, Guid.NewGuid(),
            TicketPriority.Medium, resolution ?? TimeSpan.FromHours(48), clock ?? Clock);
        configure?.Invoke(ticket);
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
    }

    private static GetTicketsQuery QueryFor(Guid categoryId) =>
        new(null, null, categoryId, null, null, null, null);

    private static async Task<SupportDesk.Application.Common.PagedResult<SupportDesk.Application.DTOs.TicketListItemDto>>
        RunAsync(GetTicketsQuery query)
    {
        await using var db = NewContext();
        var result = await new GetTicketsQueryHandler(db, TimeProvider.System).Handle(query, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    [Fact]
    public async Task Pagination_splits_results_without_overlap_and_reports_totals()
    {
        var categoryId = await SeedCategoryAsync();
        for (var i = 1; i <= 5; i++)
            await SeedTicketAsync(categoryId, $"Ticket {i}");

        var page1 = await RunAsync(QueryFor(categoryId) with { Page = 1, PageSize = 2 });
        var page2 = await RunAsync(QueryFor(categoryId) with { Page = 2, PageSize = 2 });
        var page3 = await RunAsync(QueryFor(categoryId) with { Page = 3, PageSize = 2 });

        Assert.Equal(5, page1.TotalCount);
        Assert.Equal(3, page1.TotalPages);
        Assert.True(page1.HasNext);
        Assert.False(page1.HasPrevious);
        Assert.Equal(2, page1.Items.Count);
        Assert.Equal(2, page2.Items.Count);
        Assert.Single(page3.Items);
        Assert.False(page3.HasNext);

        // الترتيب الثانوي بالـ Id: مفيش صف يتكرر أو يضيع بين الصفحات
        var allIds = page1.Items.Concat(page2.Items).Concat(page3.Items).Select(i => i.Id).ToList();
        Assert.Equal(5, allIds.Distinct().Count());
    }

    [Fact]
    public async Task Page_beyond_the_last_returns_no_items_but_keeps_the_total()
    {
        var categoryId = await SeedCategoryAsync();
        await SeedTicketAsync(categoryId, "Only one");

        var page = await RunAsync(QueryFor(categoryId) with { Page = 5, PageSize = 10 });

        Assert.Empty(page.Items);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact]
    public async Task Status_filter_returns_only_matching_tickets()
    {
        var categoryId = await SeedCategoryAsync();
        await SeedTicketAsync(categoryId, "Still open");
        await SeedTicketAsync(categoryId, "Started one", configure: t =>
        {
            t.Claim(Agent, Clock);
            t.Start(Agent, Clock);
        });

        var page = await RunAsync(QueryFor(categoryId) with { Status = TicketStatus.InProgress });

        var item = Assert.Single(page.Items);
        Assert.Equal("Started one", item.Title);
        Assert.Equal(TicketStatus.InProgress, item.Status);
    }

    [Fact]
    public async Task Overdue_filter_matches_the_business_rule()
    {
        var categoryId = await SeedCategoryAsync();
        var past = new FakeTimeProvider(DateTimeOffset.UtcNow.AddDays(-3));

        // اتعملت من 3 أيام بـ deadline ساعة: متأخرة
        await SeedTicketAsync(categoryId, "Late", clock: past, resolution: TimeSpan.FromHours(1));
        // لسه في ميعادها
        await SeedTicketAsync(categoryId, "On time");
        // اتعملت متأخرة بس اتحلّت: BR-17 بيقول مش متأخرة
        await SeedTicketAsync(categoryId, "Late but resolved", clock: past, resolution: TimeSpan.FromHours(1),
            configure: t =>
            {
                t.Claim(Agent, past);
                t.Start(Agent, past);
                t.Resolve(Agent, past);
            });

        var overdue = await RunAsync(QueryFor(categoryId) with { Overdue = true });
        var notOverdue = await RunAsync(QueryFor(categoryId) with { Overdue = false });

        var late = Assert.Single(overdue.Items);
        Assert.Equal("Late", late.Title);
        Assert.True(late.IsOverdue);

        Assert.Equal(2, notOverdue.Items.Count);
        Assert.All(notOverdue.Items, i => Assert.False(i.IsOverdue));
    }

    [Fact]
    public async Task Sorting_by_title_respects_the_direction()
    {
        var categoryId = await SeedCategoryAsync();
        await SeedTicketAsync(categoryId, "B ticket");
        await SeedTicketAsync(categoryId, "A ticket");
        await SeedTicketAsync(categoryId, "C ticket");

        var asc = await RunAsync(QueryFor(categoryId) with { SortBy = TicketSortBy.Title, SortDirection = SortDirection.Asc });
        var desc = await RunAsync(QueryFor(categoryId) with { SortBy = TicketSortBy.Title, SortDirection = SortDirection.Desc });

        Assert.Equal(new[] { "A ticket", "B ticket", "C ticket" }, asc.Items.Select(i => i.Title));
        Assert.Equal(new[] { "C ticket", "B ticket", "A ticket" }, desc.Items.Select(i => i.Title));
    }

    [Fact]
    public async Task Search_matches_part_of_the_title()
    {
        var categoryId = await SeedCategoryAsync();
        await SeedTicketAsync(categoryId, "Printer is broken");
        await SeedTicketAsync(categoryId, "Mouse is broken");

        var page = await RunAsync(QueryFor(categoryId) with { Search = "printer" });

        var item = Assert.Single(page.Items);
        Assert.Equal("Printer is broken", item.Title);
    }
}