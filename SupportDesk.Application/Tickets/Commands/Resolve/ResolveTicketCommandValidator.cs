using FluentValidation;
using SupportDesk.Application.Tickets.Commands.Resolve;

public sealed class ResolveTicketCommandValidator : AbstractValidator<ResolveTicketCommand>
{
    public ResolveTicketCommandValidator() => RuleFor(x => x.TicketId).NotEmpty();
}