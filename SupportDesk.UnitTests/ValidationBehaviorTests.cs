using FluentValidation;
using SupportDesk.Application.Behaviors;
using SupportDesk.Application.Common;
using SupportDesk.Application.Tickets.Commands.Create;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

public class ValidationBehaviorTests
{
    private static CreateTicketCommand Valid() => new(
        new Actor(Guid.NewGuid(), UserRole.Customer),
        "Printer broken", "No paper feed", Guid.NewGuid(), TicketPriority.High);

    private static ValidationBehavior<CreateTicketCommand, Result<TicketDto>> Behavior() =>
        new(new IValidator<CreateTicketCommand>[] { new CreateTicketCommandValidator() });

    [Fact]
    public async Task Invalid_command_returns_validation_failure_and_skips_handler()
    {
        var nextCalled = false;
        var command = Valid() with { Title = "", CategoryId = Guid.Empty };

        var result = await Behavior().Handle(command, _=>
        {
            nextCalled = true;
            return Task.FromResult(Result<TicketDto>.Success(null!));
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.False(nextCalled);
        Assert.Contains("Title", result.Error.Details!.Keys);        // الاتنين مع بعض مش واحد واحد
        Assert.Contains("CategoryId", result.Error.Details.Keys);
    }

    [Fact]
    public async Task Valid_command_reaches_the_handler()
    {
        var nextCalled = false;

        var result = await Behavior().Handle(Valid(), _=>
        {
            nextCalled = true;
            return Task.FromResult(Result<TicketDto>.Success(null!));
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task No_validators_means_next_is_called()
    {
        var behavior = new ValidationBehavior<CreateTicketCommand, Result<TicketDto>>(
            Array.Empty<IValidator<CreateTicketCommand>>());
        var nextCalled = false;

        await behavior.Handle(Valid(), _=>
        {
            nextCalled = true;
            return Task.FromResult(Result<TicketDto>.Success(null!));
        }, CancellationToken.None);

        Assert.True(nextCalled);
    }
}