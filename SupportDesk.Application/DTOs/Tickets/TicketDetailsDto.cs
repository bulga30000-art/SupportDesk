using SupportDesk.Domain.Enums;

namespace SupportDesk.Application.DTOs;

public sealed record TicketCommentDto(Guid Id, Guid AuthorId, string Body, DateTime CreatedAt);

public sealed record TicketHistoryDto(
    TicketHistoryAction Action,
    TicketStatus? FromStatus,
    TicketStatus? ToStatus,
    DateTime? PreviousDeadline,
    Guid? AssigneeId,
    Guid ChangedById,
    DateTime ChangedAt);

public sealed record TicketDetailsDto(
    Guid Id,
    string Title,
    string Description,
    TicketStatus Status,
    TicketPriority Priority,
    Guid CustomerId,
    Guid? AgentId,
    Guid CategoryId,
    DateTime CreatedAt,
    DateTime ResolutionDeadline,
    DateTime? ResolvedAt,
    DateTime? ClosedAt,
    IReadOnlyList<TicketCommentDto> Comments,
    IReadOnlyList<TicketHistoryDto> History);