using FluentValidation;
using SupportDesk.Application.Tickets.Queries.GetAll;

public sealed class GetTicketsQueryValidator : AbstractValidator<GetTicketsQuery>
{
    public const int MaxPageSize = 100;

    public GetTicketsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Priority).IsInEnum();
        RuleFor(x => x.SortBy).IsInEnum();
        RuleFor(x => x.SortDirection).IsInEnum();
        RuleFor(x => x.Search).MaximumLength(100);
    }
}