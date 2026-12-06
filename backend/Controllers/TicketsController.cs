using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace backend.Controllers;
[ApiController,Authorize,Route("api/tickets")]
public sealed class TicketsController(TicketService s,ILogger<TicketsController> log):ControllerBase{
 int UserId=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 [HttpGet] public IActionResult GetAll()=>Ok(s.GetAll());
 [HttpGet("{id:int}")] public IActionResult GetById(int id){var x=s.GetById(id);return x is null?NotFound():Ok(x);}
 [HttpPost,Authorize(Roles="Student")] public IActionResult Create(CreateTicketRequest r){try{var x=s.Create(r,UserId);return CreatedAtAction(nameof(GetById),new{id=x.Id},x);}catch(Exception e){log.LogError(e,"Create failed");return Problem(statusCode:500);}}
 [HttpPatch("{id:int}/assignee"),Authorize(Roles="Manager")] public IActionResult Assign(int id,AssignTicketRequest r){var x=s.Assign(id,r.AssigneeUserId,out var error);return x is not null?Ok(x):error=="Заявка не найдена."?NotFound():BadRequest(new{title=error});}
 [HttpPatch("{id:int}/status"),Authorize(Roles="Reviewer")] public IActionResult ChangeStatus(int id,ChangeTicketStatusRequest r){var current=s.GetById(id);if(current is null)return NotFound();if(current.AssigneeUserId!=UserId)return Forbid();return s.TryChangeStatus(id,r.Status,UserId,out var x,out var error)?Ok(x):Conflict(new{title=error});}
}
