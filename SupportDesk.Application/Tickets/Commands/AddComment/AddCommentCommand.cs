using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.AddComment;

public sealed record AddCommentCommand(Actor Author, Guid TicketId, string Body) : IRequest<Result<TicketDto>>;

public sealed class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public AddCommentCommandHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Result<TicketDto>> Handle(AddCommentCommand request, CancellationToken ct)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, ct);
        if (ticket is null)
            return Result<TicketDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."));

        ticket.AddComment(request.Author, request.Body, _clock);   // BR-13 (مين يعلّق: المرحلة 5)
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}