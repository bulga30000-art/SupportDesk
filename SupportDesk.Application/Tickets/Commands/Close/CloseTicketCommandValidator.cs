using FluentValidation;
using SupportDesk.Application.Tickets.Commands.Close;

public sealed class CloseTicketCommandValidator : AbstractValidator<CloseTicketCommand>
{
    public CloseTicketCommandValidator() => RuleFor(x => x.TicketId).NotEmpty();
}