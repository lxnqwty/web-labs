using backend.Data;using backend.Dtos;using backend.Models;using Microsoft.EntityFrameworkCore;
namespace backend.Services;
public sealed class TicketService(AppDbContext db){
 public IReadOnlyList<TicketResponse> GetAll()=>db.Activities.AsNoTracking().OrderByDescending(x=>x.CreatedAt).ThenByDescending(x=>x.Id).Select(x=>new TicketResponse(x.Id,x.Number,x.Title,x.CategoryId,x.Description,x.Status,x.AssigneeUserId)).ToArray();
 public TicketResponse? GetById(int id)=>db.Activities.AsNoTracking().Where(x=>x.Id==id).Select(x=>new TicketResponse(x.Id,x.Number,x.Title,x.CategoryId,x.Description,x.Status,x.AssigneeUserId)).FirstOrDefault();
 public TicketResponse Create(CreateTicketRequest r,int uid){var t=new Ticket{Title=r.Title.Trim(),CategoryId=r.CategoryId,Description=r.Description.Trim(),Status="New",CreatedAt=DateTime.UtcNow,CreatedByUserId=uid};db.Activities.Add(t);db.SaveChanges();return To(t);}
 public TicketResponse? Assign(int id,int uid,out string? error){var t=db.Activities.FirstOrDefault(x=>x.Id==id);if(t is null){error="Заявка не найдена.";return null;}if(!db.Users.Any(x=>x.Id==uid&&x.Role=="Reviewer")){error="Исполнитель должен иметь роль Reviewer.";return null;}t.AssigneeUserId=uid;db.SaveChanges();error=null;return To(t);}
 public bool TryChangeStatus(int id,string status,int uid,out TicketResponse? response,out string? error){var t=db.Activities.FirstOrDefault(x=>x.Id==id);if(t is null){response=null;error="Запись не найдена.";return false;}if(t.AssigneeUserId!=uid){response=null;error="Изменять статус может только назначенный исполнитель.";return false;}if(status=="InProgress"&&t.Status!="New"||status=="Closed"&&t.Status!="InProgress"||status=="Cancelled"&&t.Status=="Closed"||status=="New"){response=null;error="Недопустимый переход статуса.";return false;}t.Status=status;db.SaveChanges();response=To(t);error=null;return true;}
 static TicketResponse To(Ticket t)=>new(t.Id,t.Number,t.Title,t.CategoryId,t.Description,t.Status,t.AssigneeUserId);
}
