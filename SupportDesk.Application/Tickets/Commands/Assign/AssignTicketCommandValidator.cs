using FluentValidation;
using SupportDesk.Application.Tickets.Commands.Assign;

public sealed class AssignTicketCommandValidator : AbstractValidator<AssignTicketCommand>
{
    public AssignTicketCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Assignee.Id).NotEmpty();
    }
}