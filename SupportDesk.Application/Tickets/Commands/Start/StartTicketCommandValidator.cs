using FluentValidation;
using SupportDesk.Application.Tickets.Commands.Start;

public sealed class StartTicketCommandValidator : AbstractValidator<StartTicketCommand>
{
    public StartTicketCommandValidator() => RuleFor(x => x.TicketId).NotEmpty();
}
