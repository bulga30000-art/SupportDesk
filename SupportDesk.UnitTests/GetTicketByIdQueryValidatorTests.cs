using FluentValidation.TestHelper;
using SupportDesk.Application.Tickets.Queries.GetAll;
using SupportDesk.Application.Tickets.Queries.GetById;
using SupportDesk.Domain.Enums;

namespace SupportDesk.UnitTests;

public class GetTicketByIdQueryValidatorTests
{
    private readonly GetTicketByIdQueryValidator _validator = new();

    [Fact]
    public void Valid_id_passes() =>
        _validator.TestValidate(new GetTicketByIdQuery(Guid.NewGuid()))
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Empty_id_fails() =>
        _validator.TestValidate(new GetTicketByIdQuery(Guid.Empty))
            .ShouldHaveValidationErrorFor(x => x.TicketId);
}

public class GetTicketsQueryValidatorTests
{
    private readonly GetTicketsQueryValidator _validator = new();

    private static GetTicketsQuery Valid() =>
        new(null, null, null, null, null, null, null);

    [Fact]
    public void Default_query_passes() =>
        _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Page_below_one_fails(int page) =>
        _validator.TestValidate(Valid() with { Page = page })
            .ShouldHaveValidationErrorFor(x => x.Page);

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Page_size_out_of_range_fails(int size) =>
        _validator.TestValidate(Valid() with { PageSize = size })
            .ShouldHaveValidationErrorFor(x => x.PageSize);

    [Fact]
    public void Page_size_at_the_limit_passes() =>
        _validator.TestValidate(Valid() with { PageSize = 100 })
            .ShouldNotHaveValidationErrorFor(x => x.PageSize);

    [Fact]
    public void Undefined_status_fails() =>
        _validator.TestValidate(Valid() with { Status = (TicketStatus)99 })
            .ShouldHaveValidationErrorFor(x => x.Status);

    [Fact]
    public void Undefined_sort_by_fails() =>
        _validator.TestValidate(Valid() with { SortBy = (TicketSortBy)99 })
            .ShouldHaveValidationErrorFor(x => x.SortBy);

    [Fact]
    public void Too_long_search_fails() =>
        _validator.TestValidate(Valid() with { Search = new string('a', 101) })
            .ShouldHaveValidationErrorFor(x => x.Search);
}