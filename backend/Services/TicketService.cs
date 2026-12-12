using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public sealed class TicketService(AppDbContext db)
{
    public IReadOnlyList<TicketResponse> GetAll() =>
        db.Activities.AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Select(x => new TicketResponse(x.Id, x.Number, x.Title, x.CategoryId, x.Description, x.Status, x.AssigneeUserId))
            .ToArray();

    public TicketResponse? GetById(int id) =>
        db.Activities.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TicketResponse(x.Id, x.Number, x.Title, x.CategoryId, x.Description, x.Status, x.AssigneeUserId))
            .FirstOrDefault();

    public IReadOnlyList<ReviewerResponse> GetReviewers() =>
        db.Users.AsNoTracking()
            .Where(x => x.Role == "Reviewer")
            .OrderBy(x => x.FullName)
            .Select(x => new ReviewerResponse(x.Id, x.FullName))
            .ToArray();

    public TicketResponse Create(CreateTicketRequest request, int userId)
    {
        var activity = new Ticket
        {
            Title = request.Title.Trim(),
            CategoryId = request.CategoryId,
            Description = request.Description.Trim(),
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };
        db.Activities.Add(activity);
        db.SaveChanges();
        return ToResponse(activity);
    }

    public TicketResponse? Assign(int id, int reviewerId, out string? error)
    {
        var activity = db.Activities.FirstOrDefault(x => x.Id == id);
        if (activity is null)
        {
            error = "Запись не найдена.";
            return null;
        }
        if (!db.Users.Any(x => x.Id == reviewerId && x.Role == "Reviewer"))
        {
            error = "Исполнитель должен иметь роль Reviewer.";
            return null;
        }
        activity.AssigneeUserId = reviewerId;
        if (activity.Status == "New")
            activity.Status = "InProgress";
        db.SaveChanges();
        error = null;
        return ToResponse(activity);
    }

    public bool TryChangeStatus(int id, string status, int userId, out TicketResponse? response, out string? error)
    {
        var activity = db.Activities.FirstOrDefault(x => x.Id == id);
        if (activity is null)
        {
            response = null;
            error = "Запись не найдена.";
            return false;
        }
        if (activity.AssigneeUserId != userId)
        {
            response = null;
            error = "Изменять статус может только назначенный исполнитель.";
            return false;
        }

        var validTransition =
            (status == "InProgress" && activity.Status == "New") ||
            (status == "Closed" && activity.Status == "InProgress") ||
            (status == "Cancelled" && (activity.Status == "New" || activity.Status == "InProgress"));

        if (!validTransition)
        {
            response = null;
            error = "Недопустимый переход статуса.";
            return false;
        }

        activity.Status = status;
        db.SaveChanges();
        response = ToResponse(activity);
        error = null;
        return true;
    }

    private static TicketResponse ToResponse(Ticket activity) =>
        new(activity.Id, activity.Number, activity.Title, activity.CategoryId, activity.Description, activity.Status, activity.AssigneeUserId);
}
