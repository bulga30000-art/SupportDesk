
using FluentValidation.TestHelper;
using SupportDesk.Application.Tickets.Commands.Assign;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.UnitTests;

public class AssignTicketCommandValidatorTests
{
    private readonly AssignTicketCommandValidator _validator = new();

    private static AssignTicketCommand Valid() =>
        new(
            new Actor(Guid.NewGuid(), UserRole.Admin),
            Guid.NewGuid(),
            new Actor(Guid.NewGuid(), UserRole.SupportAgent)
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

    [Fact]
    public void Empty_assignee_id_fails() =>
        _validator.TestValidate(
            Valid() with
            {
                Assignee = new Actor(Guid.Empty, UserRole.SupportAgent)
            })
            .ShouldHaveValidationErrorFor(x => x.Assignee.Id);
}
