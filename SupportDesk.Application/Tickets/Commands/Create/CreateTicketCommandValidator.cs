using FluentValidation;

namespace SupportDesk.Application.Tickets.Commands.Create;

public sealed class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.CategoryId).NotEmpty();   // بيرفض Guid.Empty
        RuleFor(x => x.Priority).IsInEnum();     // بيحل مكان Enum.IsDefined
    }
}