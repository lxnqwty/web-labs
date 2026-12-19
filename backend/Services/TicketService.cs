using System.Linq.Expressions;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public sealed class TicketService(AppDbContext db)
{
    private static readonly Expression<Func<Ticket, TicketResponse>> ResponseProjection = activity =>
        new TicketResponse(
            activity.Id,
            activity.Number,
            activity.Title,
            activity.CategoryId,
            activity.Category.Name,
            activity.Description,
            activity.Status.Code,
            activity.AssigneeUserId,
            activity.AssigneeUser == null ? null : activity.AssigneeUser.FullName,
            activity.CreatedByUserId,
            activity.CreatedByUser.FullName,
            activity.CreatedAt);

    public IReadOnlyList<TicketResponse> GetAll() =>
        db.Activities.AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Select(ResponseProjection)
            .ToArray();

    public TicketResponse? GetById(int id) =>
        db.Activities.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(ResponseProjection)
            .FirstOrDefault();

    public IReadOnlyList<ReviewerResponse> GetReviewers() =>
        db.Users.AsNoTracking()
            .Where(x => x.Role.Code == "Reviewer")
            .OrderBy(x => x.FullName)
            .Select(x => new ReviewerResponse(x.Id, x.FullName))
            .ToArray();

    public TicketResponse Create(CreateTicketRequest request, int userId)
    {
        var newStatusId = db.Statuses.Where(x => x.Code == "New").Select(x => x.Id).Single();
        var activity = new Ticket
        {
            Title = request.Title.Trim(),
            CategoryId = request.CategoryId,
            Description = request.Description.Trim(),
            StatusId = newStatusId,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        db.Activities.Add(activity);
        db.SaveChanges();

        return GetById(activity.Id)!;
    }

    public TicketResponse? Assign(int id, int reviewerId, out string? error)
    {
        var activity = db.Activities.Include(x => x.Status).FirstOrDefault(x => x.Id == id);
        if (activity is null)
        {
            error = "Запись не найдена.";
            return null;
        }

        if (!db.Users.Any(x => x.Id == reviewerId && x.Role.Code == "Reviewer"))
        {
            error = "Исполнитель должен иметь роль Reviewer.";
            return null;
        }

        activity.AssigneeUserId = reviewerId;
        if (activity.Status.Code == "New")
            activity.StatusId = db.Statuses.Where(x => x.Code == "InProgress").Select(x => x.Id).Single();

        db.SaveChanges();
        error = null;
        return GetById(id);
    }

    public StatusChangeResult TryChangeStatus(int id, string status, int userId)
    {
        var activity = db.Activities.Include(x => x.Status).FirstOrDefault(x => x.Id == id);
        if (activity is null)
            return new(StatusChangeResultCode.NotFound, null, "Запись не найдена.");

        if (activity.AssigneeUserId is null)
            return new(StatusChangeResultCode.Conflict, null, "Сначала назначьте исполнителя.");

        if (activity.AssigneeUserId != userId)
            return new(StatusChangeResultCode.Forbidden, null, "Изменять статус может только назначенный исполнитель.");

        var validTransition =
            (status == "InProgress" && activity.Status.Code == "New") ||
            (status == "Closed" && activity.Status.Code == "InProgress") ||
            (status == "Cancelled" && (activity.Status.Code == "New" || activity.Status.Code == "InProgress"));

        if (!validTransition)
            return new(StatusChangeResultCode.Conflict, null, "Недопустимый переход статуса.");

        activity.StatusId = db.Statuses.Where(x => x.Code == status).Select(x => x.Id).Single();
        db.SaveChanges();

        return new(StatusChangeResultCode.Ok, GetById(id), null);
    }
}

public enum StatusChangeResultCode
{
    Ok,
    NotFound,
    Forbidden,
    Conflict
}

public sealed record StatusChangeResult(
    StatusChangeResultCode Code,
    TicketResponse? Response,
    string? Message);
