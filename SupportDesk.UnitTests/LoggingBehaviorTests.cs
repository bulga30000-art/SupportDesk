using Microsoft.Extensions.Logging.Abstractions;
using SupportDesk.Application.Behaviors;
using SupportDesk.Application.Common;
using SupportDesk.Application.Tickets.Commands.Claim;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

public class LoggingBehaviorTests
{
    private readonly LoggingBehavior<ClaimTicketCommand, Result<TicketDto>> _behavior =
        new(NullLogger<LoggingBehavior<ClaimTicketCommand, Result<TicketDto>>>.Instance);

    private static readonly ClaimTicketCommand Cmd =
        new(new Actor(Guid.NewGuid(), UserRole.SupportAgent), Guid.NewGuid());

    [Fact]
    public async Task Unexpected_exception_is_rethrown_not_swallowed() =>
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _behavior.Handle(Cmd, _=> throw new InvalidOperationException("boom"), CancellationToken.None));

    [Fact]
    public async Task Failed_result_passes_through_unchanged()
    {
        var failure = Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "x"));

        var result = await _behavior.Handle(Cmd, _=> Task.FromResult(failure), CancellationToken.None);

        Assert.Same(failure, result);
    }
}