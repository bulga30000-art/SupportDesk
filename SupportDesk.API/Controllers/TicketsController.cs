using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportDesk.API.Extensions;
using SupportDesk.Application.Tickets.Commands.AddComment;
using SupportDesk.Application.Tickets.Commands.Assign;
using SupportDesk.Application.Tickets.Commands.Claim;
using SupportDesk.Application.Tickets.Commands.Close;
using SupportDesk.Application.Tickets.Commands.Create;
using SupportDesk.Application.Tickets.Commands.Reopen;
using SupportDesk.Application.Tickets.Commands.Resolve;
using SupportDesk.Application.Tickets.Commands.Start;
using SupportDesk.Application.Tickets.Queries.GetAll;
using SupportDesk.Application.Tickets.Queries.GetById;
using SupportDesk.Domain.Enums;
using SupportDesk.Domain.ValueObjects;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ISender _sender;

    public TicketsController(ISender sender) => _sender = sender;

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new CreateTicketCommand(
            TempActor.From(Request), request.Title, request.Description,
            request.CategoryId, request.Priority), ct);

        return result.ToActionResult(this, dto =>CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetTicketByIdQuery(id), ct);
        return result.ToActionResult(this);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetTicketsRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new GetTicketsQuery(
            request.Status, request.Priority, request.CategoryId, request.AgentId, request.CustomerId,
            request.Overdue, request.Search, request.SortBy, request.SortDirection,
            request.Page, request.PageSize), ct);

        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/claim")]
    public async Task<IActionResult> Claim(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new ClaimTicketCommand(TempActor.From(Request), id), ct);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> Assign(Guid id, AssignTicketRequest request, CancellationToken ct)
    {
        var assignee = new Actor(request.AgentId, request.AgentRole);   // مؤقت لحد المرحلة 5
        var result = await _sender.Send(new AssignTicketCommand(TempActor.From(Request), id, assignee), ct);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new StartTicketCommand(TempActor.From(Request), id), ct);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/resolve")]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new ResolveTicketCommand(TempActor.From(Request), id), ct);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new CloseTicketCommand(TempActor.From(Request), id), ct);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/reopen")]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new ReopenTicketCommand(TempActor.From(Request), id), ct);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/comments")]
    public async Task<IActionResult> AddComment(Guid id, AddCommentRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new AddCommentCommand(TempActor.From(Request), id, request.Body), ct);
        return result.ToActionResult(this);
    }
}

public record CreateTicketRequest(string Title, string Description, Guid CategoryId, TicketPriority Priority);

// مؤقت: الدور المفروض يجي من جدول المستخدمين (المرحلة 5)
public record AssignTicketRequest(Guid AgentId, UserRole AgentRole);

public record AddCommentRequest(string Body);

public record GetTicketsRequest(
    TicketStatus? Status,
    TicketPriority? Priority,
    Guid? CategoryId,
    Guid? AgentId,
    Guid? CustomerId,
    bool? Overdue,
    string? Search,
    TicketSortBy SortBy = TicketSortBy.CreatedAt,
    SortDirection SortDirection = SortDirection.Desc,
    int Page = 1,
    int PageSize = 20);