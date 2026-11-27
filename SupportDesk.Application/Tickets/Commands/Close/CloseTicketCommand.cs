using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.Close;

public sealed record CloseTicketCommand(Actor Actor, Guid TicketId) : IRequest<Result<TicketDto>>;

public sealed class CloseTicketCommandHandler : IRequestHandler<CloseTicketCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public CloseTicketCommandHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Result<TicketDto>> Handle(CloseTicketCommand request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);
        if (ticket is null)
            return Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."));

        ticket.Close(request.Actor, _clock);   // BR-10
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}