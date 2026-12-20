using System.Security.Claims;
using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var b = WebApplication.CreateBuilder(args);
var cs = b.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(cs))
    throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection.");

b.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(cs));
b.Services.AddScoped<TicketService>();
b.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
b.Services.AddScoped<IAppInfoService, AppInfoService>();
b.Services.AddControllers();
b.Services.AddProblemDetails();
b.Services.AddEndpointsApiExplorer();
b.Services.AddSwaggerGen();

b.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

b.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".WebLabs.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

b.Services.AddAuthorization();

var app = b.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapPost("/api/auth/login", async (
    LoginDto dto,
    AppDbContext db,
    IPasswordHasher<User> hasher,
    HttpContext http) =>
{
    var user = db.Users
        .Include(x => x.Role)
        .SingleOrDefault(x => x.Login == dto.Login.Trim());

    if (user is null ||
        hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Role, user.Role.Code),
        new Claim("login", user.Login)
    };
    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await http.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity));

    return Results.Ok(new
    {
        user = new
        {
            id = user.Id,
            fullName = user.FullName,
            login = user.Login,
            role = user.Role.Code
        }
    });
});

app.MapGet("/api/auth/me", (ClaimsPrincipal principal) =>
{
    var id = int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    return Results.Ok(new
    {
        user = new
        {
            id,
            fullName = principal.FindFirstValue(ClaimTypes.Name),
            login = principal.FindFirstValue("login"),
            role = principal.FindFirstValue(ClaimTypes.Role)
        }
    });
}).RequireAuthorization();

app.MapPost("/api/auth/logout", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.NoContent();
});

app.MapGet("/health", () => Results.Text("ok"));
app.MapGet("/ready", async (AppDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok(new { status = "ready" })
        : Results.Problem("PostgreSQL недоступен.", statusCode: 503));
app.MapGet("/info", (IAppInfoService s) => Results.Ok(s.GetInfo()));

await Seed(app);
app.Run();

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

record LoginDto(string Login, string Password);
