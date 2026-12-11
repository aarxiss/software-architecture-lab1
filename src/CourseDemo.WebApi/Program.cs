using CourseDemo.Application;
using CourseDemo.Domain;
using CourseDemo.Infrastructure;
using CourseDemo.Application.Events;
using CourseDemo.WebApi.Events;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var databasePath = builder.Configuration["DemoDatabase"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "workshops.db");
builder.Services.AddDbContext<WorkshopDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddScoped<IWorkshopStore, SqliteWorkshopStore>();
builder.Services.AddScoped<WorkshopService>();
builder.Services.AddScoped<IEventPublisher, EventPublisher>();
builder.Services.AddScoped<IEventHandler<WorkshopCreatedEvent>, WorkshopCreatedLogHandler>();
builder.Services.AddScoped<IEventHandler<AttendeeRegisteredToWorkshopEvent>, AttendeeRegisteredLogHandler>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WorkshopDbContext>();
    db.Database.EnsureCreated();
    if (!db.Workshops.Any())
    {
        db.Workshops.Add(new Workshop(new WorkshopTitle("Основи кераміки"), "Практичний майстер-клас для початківців", 2));
        db.SaveChanges();
    }
}

app.Use(async (context, next) =>
{
    try { await next(context); }
    catch (Exception ex) when (ex is DomainRuleException or WorkshopNotFoundException or ConcurrentChangeException)
    {
        context.Response.StatusCode = ex switch
        {
            WorkshopNotFoundException => 404,
            ConcurrentChangeException => 409,
            _ => 400
        };
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.MapGet("/", () => Results.Content("<html lang='uk'><meta charset='utf-8'><title>WorkshopDemo</title><h1>Майстер-класи</h1><p>API для реєстрації учасників на практичні майстер-класи.</p><a href='/workshops'>Переглянути майстер-класи (JSON)</a></html>", "text/html; charset=utf-8"));
app.MapGet("/workshops", (WorkshopService service, CancellationToken ct) => service.List(ct));
app.MapGet("/workshops/{id:guid}", (Guid id, WorkshopService service, CancellationToken ct) => service.Get(id, ct));
app.MapPost("/workshops", async (CreateWorkshopRequest request, WorkshopService service, CancellationToken ct) =>
{
    var workshop = await service.Create(request.Title, request.Description, request.Capacity, ct);
    return Results.Created($"/workshops/{workshop.Id}", workshop);
});
app.MapPost("/workshops/{id:guid}/registrations", (Guid id, RegisterAttendeeRequest request, WorkshopService service, CancellationToken ct) =>
    service.Register(id, request.AttendeeId, ct));
app.Run();

public sealed record CreateWorkshopRequest(string? Title, string? Description, int Capacity);
public sealed record RegisterAttendeeRequest(Guid AttendeeId);
