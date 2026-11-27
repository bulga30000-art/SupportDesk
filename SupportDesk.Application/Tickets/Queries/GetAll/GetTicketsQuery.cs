using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Application.DTOs;
using SupportDesk.Domain.Entities;
using SupportDesk.Domain.Enums;

namespace SupportDesk.Application.Tickets.Queries.GetAll;

public enum TicketSortBy { CreatedAt, ResolutionDeadline, Title }

public enum SortDirection { Asc, Desc }

public sealed record GetTicketsQuery(
    TicketStatus? Status,
    TicketPriority? Priority,
    Guid? CategoryId,
    Guid? AgentId,
    Guid? CustomerId,
    bool? Overdue,
    string? Search,
    TicketSortBy SortBy = TicketSortBy.CreatedAt,
    SortDirection SortDirection = SortDirection.Desc,
    int Page = 1,
    int PageSize = 20) : IRequest<Result<PagedResult<TicketListItemDto>>>;


public sealed class GetTicketsQueryHandler
    : IRequestHandler<GetTicketsQuery, Result<PagedResult<TicketListItemDto>>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public GetTicketsQueryHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Result<PagedResult<TicketListItemDto>>> Handle(
        GetTicketsQuery request, CancellationToken ct)
    {
        var now = _clock.GetUtcNow().UtcDateTime;

        IQueryable<Ticket> query = _db.Tickets.AsNoTracking();

        // Filtering
        if (request.Status is { } status)
            query = query.Where(t => t.Status == status);

        if (request.Priority is { } priority)
            query = query.Where(t => t.Priority == priority);

        if (request.CategoryId is { } categoryId)
            query = query.Where(t => t.CategoryId == categoryId);

        if (request.AgentId is { } agentId)
            query = query.Where(t => t.AgentId == agentId);

        if (request.CustomerId is { } customerId)
            query = query.Where(t => t.CustomerId == customerId);

        // BR-17: متأخرة = Open أو InProgress وبعد الـ deadline
        if (request.Overdue is true)
            query = query.Where(t =>
                (t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress)
                && t.ResolutionDeadline < now);
        else if (request.Overdue is false)
            query = query.Where(t =>
                !((t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress)
                  && t.ResolutionDeadline < now));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t => t.Title.Contains(term));   // LIKE '%term%': مبيستفادش من index
        }

        var totalCount = await query.CountAsync(ct);

        // Sorting + Pagination + Projection
        var items = await ApplySort(query, request.SortBy, request.SortDirection)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TicketListItemDto(
                t.Id, t.Title, t.Status, t.Priority,
                t.CategoryId, t.CustomerId, t.AgentId,
                t.CreatedAt, t.ResolutionDeadline,
                (t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress)
                    && t.ResolutionDeadline < now))
            .ToListAsync(ct);

        return Result<PagedResult<TicketListItemDto>>.Success(
            new PagedResult<TicketListItemDto>(items, request.Page, request.PageSize, totalCount));
    }

    // الترتيب الثانوي بـ Id مهم: من غيره الصفحات ممكن تتكرر فيها صفوف لو القيم متساوية
    private static IOrderedQueryable<Ticket> ApplySort(
        IQueryable<Ticket> query, TicketSortBy sortBy, SortDirection direction)
    {
        var desc = direction == SortDirection.Desc;

        return sortBy switch
        {
            TicketSortBy.ResolutionDeadline => desc
                ? query.OrderByDescending(t => t.ResolutionDeadline).ThenBy(t => t.Id)
                : query.OrderBy(t => t.ResolutionDeadline).ThenBy(t => t.Id),

            TicketSortBy.Title => desc
                ? query.OrderByDescending(t => t.Title).ThenBy(t => t.Id)
                : query.OrderBy(t => t.Title).ThenBy(t => t.Id),

            _ => desc
                ? query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id)
                : query.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
        };
    }
}