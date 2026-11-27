using FluentValidation.TestHelper;
using SupportDesk.Application.Tickets.Commands.Create;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.UnitTests;

public class CreateTicketCommandValidatorTests
{
    private readonly CreateTicketCommandValidator _validator = new();

    private static CreateTicketCommand Valid() => new(
        new Actor(Guid.NewGuid(), UserRole.Customer),
        "Printer broken", "No paper feed", Guid.NewGuid(), TicketPriority.High);

    [Fact]
    public void Valid_command_passes() =>
        _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Blank_title_fails() =>
        _validator.TestValidate(Valid() with { Title = "   " })
            .ShouldHaveValidationErrorFor(x => x.Title);

    [Fact]
    public void Empty_category_fails() =>
        _validator.TestValidate(Valid() with { CategoryId = Guid.Empty })
            .ShouldHaveValidationErrorFor(x => x.CategoryId);

    [Fact]
    public void Undefined_priority_fails() =>
        _validator.TestValidate(Valid() with { Priority = (TicketPriority)99 })
            .ShouldHaveValidationErrorFor(x => x.Priority);

    [Fact]
    public void Too_long_title_fails() =>
        _validator.TestValidate(Valid() with { Title = new string('a', 201) })
            .ShouldHaveValidationErrorFor(x => x.Title);
}