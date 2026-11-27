using SupportDesk.Domain.Enums;

namespace SupportDesk.Application.DTOs;

public sealed record TicketListItemDto(
    Guid Id,
    string Title,
    TicketStatus Status,
    TicketPriority Priority,
    Guid CategoryId,
    Guid CustomerId,
    Guid? AgentId,
    DateTime CreatedAt,
    DateTime ResolutionDeadline,
    bool IsOverdue);