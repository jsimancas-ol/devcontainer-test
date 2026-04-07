using Microsoft.EntityFrameworkCore;
using Pomodoro.Api.Data;
using Pomodoro.Api.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=pomodoro.db";

builder.Services.AddDbContext<PomodoroDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PomodoroDbContext>();
    db.Database.EnsureCreated();

    if (!db.Tasks.Any())
    {
        db.Tasks.AddRange(
            new PomodoroTask { Title = "finish logic", IsCompleted = true },
            new PomodoroTask { Title = "finish set up css", IsCompleted = false },
            new PomodoroTask { Title = "polish", IsCompleted = false },
            new PomodoroTask { Title = "add sounds", IsCompleted = true },
            new PomodoroTask { Title = "add local storage", IsCompleted = false }
        );

        db.SaveChanges();
    }
}

app.UseCors("frontend");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/time", () =>
{
    return Results.Ok(new { utc = DateTime.UtcNow });
});

app.MapGet("/api/tasks", async (PomodoroDbContext db) =>
{
    var tasks = await db.Tasks
        .AsNoTracking()
        .OrderBy(t => t.Id)
        .ToListAsync();

    return Results.Ok(tasks);
});

app.MapPost("/api/tasks", async (PomodoroTaskInput input, PomodoroDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    var task = new PomodoroTask
    {
        Title = input.Title.Trim(),
        IsCompleted = input.IsCompleted
    };

    db.Tasks.Add(task);
    await db.SaveChangesAsync();

    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapPut("/api/tasks/{id:int}", async (int id, PomodoroTaskInput input, PomodoroDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    task.Title = input.Title.Trim();
    task.IsCompleted = input.IsCompleted;

    await db.SaveChangesAsync();

    return Results.Ok(task);
});

app.MapDelete("/api/tasks/{id:int}", async (int id, PomodoroDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null)
    {
        return Results.NotFound();
    }

    db.Tasks.Remove(task);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();

public record PomodoroTaskInput(string Title, bool IsCompleted);