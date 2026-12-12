using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public sealed class TicketsController(TicketService ticketService) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public IActionResult GetAll() => Ok(ticketService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var ticket = ticketService.GetById(id);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpGet("reviewers")]
    [Authorize(Roles = "Manager")]
    public IActionResult GetReviewers() => Ok(ticketService.GetReviewers());

    [HttpPost]
    [Authorize(Roles = "Student")]
    public IActionResult Create(CreateTicketRequest request)
    {
        var ticket = ticketService.Create(request, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Manager")]
    public IActionResult Assign(int id, AssignTicketRequest request)
    {
        var ticket = ticketService.Assign(id, request.AssigneeUserId, out var error);
        if (ticket is not null) return Ok(ticket);

        return error == "Запись не найдена."
            ? NotFound(new { title = error })
            : BadRequest(new { title = error });
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Reviewer")]
    public IActionResult ChangeStatus(int id, ChangeTicketStatusRequest request)
    {
        var result = ticketService.TryChangeStatus(id, request.Status, CurrentUserId);

        return result.Code switch
        {
            StatusChangeResultCode.Ok => Ok(result.Response),
            StatusChangeResultCode.NotFound => NotFound(new { title = result.Message }),
            StatusChangeResultCode.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Недостаточно прав.",
                detail: result.Message),
            StatusChangeResultCode.Conflict => Conflict(new { title = result.Message }),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Не удалось обработать запрос.")
        };
    }
}
