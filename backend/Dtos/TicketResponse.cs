namespace backend.Dtos;

public sealed record TicketResponse(
    int Id,
    int Number,
    string Title,
    int CategoryId,
    string CategoryName,
    string Description,
    string Status,
    int? AssigneeUserId,
    string? AssigneeFullName,
    int CreatedByUserId,
    string CreatedByFullName,
    DateTime CreatedAt);
