using SupportDesk.Application.Behaviors;
using SupportDesk.Application.Common;
using SupportDesk.Application.Tickets.Commands.Claim;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.Exceptions;
using SupportDesk.Domain.ValueObjects;

public class DomainExceptionBehaviorTests
{
    private readonly DomainExceptionBehavior<ClaimTicketCommand, Result<TicketDto>> _behavior = new();
    private static readonly ClaimTicketCommand Cmd =
        new(new Actor(Guid.NewGuid(), UserRole.SupportAgent), Guid.NewGuid());

    [Fact]
    public async Task DomainException_becomes_a_business_rule_failure()
    {
        var result = await _behavior.Handle(Cmd, _ => throw new DomainException("Ticket already assigned."), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.BusinessRule, result.Error!.Type);
        Assert.Equal("Ticket already assigned.", result.Error.Message);
    }

    [Fact]
    public async Task Other_exceptions_are_not_swallowed() =>
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _behavior.Handle(Cmd, _ => throw new InvalidOperationException(), CancellationToken.None));

    [Fact]
    public async Task Successful_result_passes_through()
    {
        var ok = Result<TicketDto>.Success(null!);   // القيمة مش مهمة هنا
        var result = await _behavior.Handle(Cmd, _ => Task.FromResult(ok), CancellationToken.None);
        Assert.True(result.IsSuccess);
    }
}