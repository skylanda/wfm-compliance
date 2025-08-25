using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Data;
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
builder.Services.AddRazorPages();
builder.Services.AddScoped<WfmCompliance.Web.Services.ReportingService>();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.MapRazorPages();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

// Auto-migrate + seed demo data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await scope.ServiceProvider.GetRequiredService<SeedingService>().EnsureSeedAsync();
}

app.Run();
