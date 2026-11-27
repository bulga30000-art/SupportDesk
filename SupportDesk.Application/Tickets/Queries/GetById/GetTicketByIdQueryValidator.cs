using FluentValidation;
using SupportDesk.Application.Tickets.Queries.GetById;

public sealed class GetTicketByIdQueryValidator : AbstractValidator<GetTicketByIdQuery>
{
    public GetTicketByIdQueryValidator() => RuleFor(x => x.TicketId).NotEmpty();
}