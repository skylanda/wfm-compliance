using Microsoft.EntityFrameworkCore;
using System.Text;
using WfmCompliance.Web.Data;
using WfmCompliance.Web.Domain;
using WfmCompliance.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages
builder.Services.AddRazorPages();

// EF Core (SQLite) — reads "ConnectionStrings:Default" from appsettings.json
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=./wfm.db"));

// App services
builder.Services.AddScoped<ReportingService>();
builder.Services.AddScoped<SeedingService>();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.MapRazorPages();

// ===== CSV export: today's tasks (safe CSV + no tracking) =====
app.MapGet("/export/tasks", async (AppDbContext db) =>
{
    static string Csv(string? s) => "\"" + (s ?? string.Empty).Replace("\"", "\"\"") + "\"";

    var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);

    var rows = await db.TaskSchedules
        .AsNoTracking()
        .Where(ts => ts.DueDate == today)
        .Select(ts => new
        {
            Store = ts.Store.Name,
            Task = ts.TaskType.Name,
            DueDate = ts.DueDate,
            DueBy = ts.DueByTime,
            Completed = db.TaskCompletions.Any(c => c.TaskScheduleId == ts.TaskScheduleId)
        })
        .OrderBy(r => r.Store).ThenBy(r => r.Task)
        .ToListAsync();

    var sb = new StringBuilder();
    sb.AppendLine("Store,Task,DueDate,DueBy,Completed");
    foreach (var r in rows)
        sb.AppendLine($"{Csv(r.Store)},{Csv(r.Task)},{r.DueDate:yyyy-MM-dd},{r.DueBy:HH:mm},{r.Completed}");

    var bytes = Encoding.UTF8.GetBytes(sb.ToString());
    return Results.File(bytes, "text/csv", $"tasks-{today:yyyyMMdd}.csv");
});

// ===== API: mark a scheduled task as completed =====
app.MapPost("/api/tasks/{id:int}/complete", async (int id, AppDbContext db) =>
{
    // Already completed? no-op
    if (await db.TaskCompletions.AnyAsync(c => c.TaskScheduleId == id))
        return Results.Ok();

    var sched = await db.TaskSchedules.FirstOrDefaultAsync(ts => ts.TaskScheduleId == id);
    if (sched is null) return Results.NotFound();

    // Pick any employee from the same store to attribute completion
    var employeeId = await db.Employees
        .Where(e => e.StoreId == sched.StoreId)
        .Select(e => e.EmployeeId)
        .FirstOrDefaultAsync();

    if (employeeId == 0) return Results.BadRequest("No employee found for store.");

    db.TaskCompletions.Add(new TaskCompletion
    {
        TaskScheduleId = id,
        CompletedByEmployeeId = employeeId,
        CompletedAtUtc = DateTime.UtcNow,
        IsCompliant = true
    });

    await db.SaveChangesAsync();
    return Results.Ok();
});

// Auto-migrate + seed demo data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<SeedingService>().EnsureSeedAsync();
}

app.Run();
