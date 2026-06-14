using Microsoft.EntityFrameworkCore;
using FoodTastingCompetitionReportSystem.Data;
using FoodTastingCompetitionReportSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// ── MVC ──────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ── MySQL via Pomelo EF Core ──────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ── Register Services ─────────────────────────────────────────
builder.Services.AddScoped<ImportService>();
builder.Services.AddScoped<ScoringService>();

var app = builder.Build();

// ── Middleware ────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// ── Default route → Judging Screen ───────────────────────────
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=JudgingScreen}/{action=Index}/{id?}");

// ── Auto-create/migrate database on startup ───────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();