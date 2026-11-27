using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.Claim;

public sealed record ClaimTicketCommand(Actor Actor, Guid TicketId) : IRequest<Result<TicketDto>>;

public sealed class ClaimTicketCommandHandler : IRequestHandler<ClaimTicketCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public ClaimTicketCommandHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Result<TicketDto>> Handle(ClaimTicketCommand request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);
        if (ticket is null)
            return Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."));

        ticket.Claim(request.Actor, _clock);   // الـ Domain لسه بيرمي DomainException لو القاعدة اتخالفت
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}