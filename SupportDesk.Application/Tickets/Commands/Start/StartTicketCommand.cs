using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.Start;

public sealed record StartTicketCommand(Actor Actor, Guid TicketId) : IRequest<Result<TicketDto>>;

public sealed class StartTicketCommandHandler : IRequestHandler<StartTicketCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public StartTicketCommandHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Result<TicketDto>> Handle(StartTicketCommand request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);
        if (ticket is null)
            return Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."));

        ticket.Start(request.Actor, _clock);   // BR-08
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}