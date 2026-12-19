using System.Text;
using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
var b=WebApplication.CreateBuilder(args);
var cs=b.Configuration.GetConnectionString("DefaultConnection");if(string.IsNullOrWhiteSpace(cs))throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection.");
var secret=b.Configuration["Jwt:Key"];
if(string.IsNullOrWhiteSpace(secret)||Encoding.UTF8.GetByteCount(secret)<32)throw new InvalidOperationException("Set Jwt__Key to at least 32 bytes.");
b.Services.AddDbContext<AppDbContext>(o=>o.UseNpgsql(cs));
b.Services.AddScoped<TicketService>();b.Services.AddScoped<IPasswordHasher<User>,PasswordHasher<User>>();b.Services.AddScoped<IAppInfoService, AppInfoService>();
b.Services.AddControllers();b.Services.AddProblemDetails();b.Services.AddEndpointsApiExplorer();b.Services.AddSwaggerGen();
b.Services.AddCors(o=>o.AddPolicy("Frontend",p=>p.WithOrigins("http://localhost:5173","http://127.0.0.1:5173").AllowAnyHeader().AllowAnyMethod()));
var issuer=b.Configuration["Jwt:Issuer"]??"web-labs";var audience=b.Configuration["Jwt:Audience"]??"web-labs-client";
b.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidIssuer=issuer,ValidateAudience=true,ValidAudience=audience,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),ValidateLifetime=true,ClockSkew=TimeSpan.FromSeconds(30),NameClaimType=System.Security.Claims.ClaimTypes.Name,RoleClaimType=System.Security.Claims.ClaimTypes.Role});
b.Services.AddAuthorization();
var app=b.Build();if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseExceptionHandler();app.UseStatusCodePages();app.UseCors("Frontend");app.UseAuthentication();app.UseAuthorization();app.MapControllers();
app.MapPost("/api/auth/login",(LoginDto dto,AppDbContext db,IPasswordHasher<User> hasher)=>{
 var u=db.Users.Include(x=>x.Role).SingleOrDefault(x=>x.Login==dto.Login.Trim());
 if(u is null||hasher.VerifyHashedPassword(u,u.PasswordHash,dto.Password)==PasswordVerificationResult.Failed)return Results.Unauthorized();
 var claims=new[]{new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier,u.Id.ToString()),new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name,u.FullName),new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role,u.Role.Code),new System.Security.Claims.Claim("login",u.Login)};
 var token=new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(issuer,audience,claims,expires:DateTime.UtcNow.AddHours(2),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),SecurityAlgorithms.HmacSha256));
 return Results.Ok(new{token=new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token),user=new{id=u.Id,fullName=u.FullName,login=u.Login,role=u.Role.Code}});
});
app.MapGet("/health",()=>Results.Text("ok"));app.MapGet("/ready",async(AppDbContext db)=>await db.Database.CanConnectAsync()?Results.Ok(new{status="ready"}):Results.Problem("PostgreSQL недоступен.",statusCode:503));app.MapGet("/info",(IAppInfoService s)=>Results.Ok(s.GetInfo()));
await Seed(app);app.Run();
static async Task Seed(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    var demoUsers = new[]
    {
        (Login: "andrey.student", FullName: "Андрей Карабаев", RoleCode: "Student", Password: "Student123!"),
        (Login: "ivan.reviewer", FullName: "Иван Петров", RoleCode: "Reviewer", Password: "Reviewer123!"),
        (Login: "maria.manager", FullName: "Мария Сидорова", RoleCode: "Manager", Password: "Manager123!")
    };

    foreach (var demo in demoUsers)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Login == demo.Login);
        if (user is null)
        {
            user = new User
            {
                Login = demo.Login,
                FullName = demo.FullName,
                RoleId = await db.Roles.Where(x => x.Code == demo.RoleCode).Select(x => x.Id).SingleAsync()
            };
            user.PasswordHash = hasher.HashPassword(user, demo.Password);
            db.Users.Add(user);
        }
        else if (string.IsNullOrEmpty(user.PasswordHash))
        {
            user.PasswordHash = hasher.HashPassword(user, demo.Password);
        }
    }

    if (db.ChangeTracker.HasChanges())
        await db.SaveChangesAsync();
}
record LoginDto(string Login,string Password);
