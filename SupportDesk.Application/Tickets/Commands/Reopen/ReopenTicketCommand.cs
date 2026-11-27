using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Application.Options;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.Reopen;

public sealed record ReopenTicketCommand(Actor Actor, Guid TicketId) : IRequest<Result<TicketDto>>;

public sealed class ReopenTicketCommandHandler : IRequestHandler<ReopenTicketCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;
    private readonly SlaOptions _sla;

    public ReopenTicketCommandHandler(IApplicationDbContext db, TimeProvider clock, IOptions<SlaOptions> sla)
    {
        _db = db;
        _clock = clock;
        _sla = sla.Value;
    }

    public async Task<Result<TicketDto>> Handle(ReopenTicketCommand request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);
        if (ticket is null)
            return Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."));

        // BR-12, BR-19: الـ Domain ميعرفش الـ config، فالمدة بتيجي من هنا (D10)
        ticket.Reopen(request.Actor, _sla.For(ticket.Priority), _clock);
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}