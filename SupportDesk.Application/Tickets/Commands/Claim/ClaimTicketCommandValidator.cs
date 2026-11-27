using FluentValidation;
using SupportDesk.Application.Tickets.Commands.Claim;

public sealed class ClaimTicketCommandValidator : AbstractValidator<ClaimTicketCommand>
{
    public ClaimTicketCommandValidator() => RuleFor(x => x.TicketId).NotEmpty();
}