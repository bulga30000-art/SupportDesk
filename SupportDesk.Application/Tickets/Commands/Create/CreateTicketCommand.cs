using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Application.Options;
using SupportDesk.Domain.Entities;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Tickets.Commands.Create;

public sealed record CreateTicketCommand(
    Actor Actor, string Title, string Description, Guid CategoryId, TicketPriority Priority)
    : IRequest<Result<TicketDto>>;

public sealed class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Result<TicketDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;
    private readonly SlaOptions _sla;

    public CreateTicketCommandHandler(IApplicationDbContext db, TimeProvider clock, IOptions<SlaOptions> sla)
    {
        _db = db;
        _clock = clock;
        _sla = sla.Value;
    }

    public async Task<Result<TicketDto>> Handle(CreateTicketCommand request, CancellationToken ct)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == request.CategoryId, ct);
        if (!categoryExists)
            return Result<TicketDto>.Failure(Error.NotFound("Category.NotFound", "Category not found."));

        var ticket = new Ticket(request.Title, request.Description, request.CategoryId,
            request.Actor.Id, request.Priority, _sla.For(request.Priority), _clock);

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);

        return Result<TicketDto>.Success(TicketDto.From(ticket));
    }
}