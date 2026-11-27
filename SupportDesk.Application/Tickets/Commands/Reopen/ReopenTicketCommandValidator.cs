using FluentValidation;
using SupportDesk.Application.Tickets.Commands.Reopen;

public sealed class ReopenTicketCommandValidator : AbstractValidator<ReopenTicketCommand>
{
    public ReopenTicketCommandValidator() => RuleFor(x => x.TicketId).NotEmpty();
}