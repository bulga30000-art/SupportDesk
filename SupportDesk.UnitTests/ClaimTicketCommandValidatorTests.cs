
using FluentValidation.TestHelper;
using SupportDesk.Application.Tickets.Commands.Claim;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.UnitTests;

public class ClaimTicketCommandValidatorTests
{
    private readonly ClaimTicketCommandValidator _validator = new();

    private static ClaimTicketCommand Valid() =>
        new(
            new Actor(Guid.NewGuid(), UserRole.SupportAgent),
            Guid.NewGuid()
        );

    [Fact]
    public void Valid_command_passes() =>
        _validator.TestValidate(Valid())
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Empty_ticket_id_fails() =>
        _validator.TestValidate(
            Valid() with { TicketId = Guid.Empty })
            .ShouldHaveValidationErrorFor(x => x.TicketId);
}
