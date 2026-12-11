using CourseDemo.Application;
using CourseDemo.Infrastructure;
using CourseDemo.Application.Events;
using CourseDemo.WebApi.Events;
using CourseDemo.WebApi.Endpoints;
using CourseDemo.WebApi.Middleware;
using CourseDemo.WebApi.Startup;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var databasePath = builder.Configuration["DemoDatabase"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "workshops.db");
builder.Services.AddDbContext<WorkshopDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddScoped<IWorkshopStore, SqliteWorkshopStore>();
builder.Services.AddScoped<WorkshopService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<WorkshopDatabaseInitializer>();
builder.Services.AddScoped<IEventPublisher, EventPublisher>();
builder.Services.AddScoped<IEventHandler<WorkshopCreatedEvent>, WorkshopCreatedLogHandler>();
builder.Services.AddScoped<IEventHandler<AttendeeRegisteredToWorkshopEvent>, AttendeeRegisteredLogHandler>();
var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<WorkshopDatabaseInitializer>().InitializeAsync();
}

app.UseMiddleware<WorkshopExceptionMiddleware>();
app.MapWorkshopEndpoints();
app.Run();
