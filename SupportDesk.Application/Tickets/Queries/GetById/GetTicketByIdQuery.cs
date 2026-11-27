using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Application.DTOs;

namespace SupportDesk.Application.Tickets.Queries.GetById;

public sealed record GetTicketByIdQuery(Guid TicketId) : IRequest<Result<TicketDetailsDto>>;

public sealed class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, Result<TicketDetailsDto>>
{
    private readonly IApplicationDbContext _db;

    public GetTicketByIdQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<Result<TicketDetailsDto>> Handle(GetTicketByIdQuery request, CancellationToken ct)
    {
        var ticket = await _db.Tickets
            .AsNoTracking()
            .Where(t => t.Id == request.TicketId)
            .Select(t => new TicketDetailsDto(
                t.Id, t.Title, t.Description, t.Status, t.Priority,
                t.CustomerId, t.AgentId, t.CategoryId,
                t.CreatedAt, t.ResolutionDeadline, t.ResolvedAt, t.ClosedAt,
                t.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new TicketCommentDto(c.Id, c.AuthorId, c.Body, c.CreatedAt))
                    .ToList(),
                t.History
                    .OrderBy(h => h.ChangedAt)
                    .Select(h => new TicketHistoryDto(
                        h.Action, h.FromStatus, h.ToStatus, h.PreviousDeadline,
                        h.AssigneeId, h.ChangedById, h.ChangedAt))
                    .ToList()))
            .FirstOrDefaultAsync(ct);

        return ticket is null
            ? Result<TicketDetailsDto>.Failure(Error.NotFound("Ticket.NotFound", "Ticket not found."))
            : Result<TicketDetailsDto>.Success(ticket);
    }
}