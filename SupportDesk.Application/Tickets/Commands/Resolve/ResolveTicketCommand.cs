using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.Resolve;

public sealed record ResolveTicketCommand(Actor Actor, Guid TicketId) : IRequest<Result<TicketDto>>;

public sealed class ResolveTicketCommandHandler : IRequestHandler<ResolveTicketCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public ResolveTicketCommandHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Result<TicketDto>> Handle(ResolveTicketCommand request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);
        if (ticket is null)
            return Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."));

        ticket.Resolve(request.Actor, _clock);   // BR-09
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}