using LibraryHub.Api.Data;
using LibraryHub.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var provider = builder.Configuration["Database:Provider"] ?? "Postgres";
builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    if (provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
    {
        options.UseInMemoryDatabase(builder.Configuration["Database:Name"] ?? "LibraryHub");
    }
    else
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("Library"));
    }
});

builder.Services.Configure<LoanPolicy>(builder.Configuration.GetSection(LoanPolicy.SectionName));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<LoanService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddDbContextCheck<LibraryDbContext>("database");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await db.Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<TimeProvider>());
}

app.UseMiddleware<LibraryExceptionMiddleware>();
app.MapOpenApi();
app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/api/version", () => new
{
    name = "LibraryHub",
    version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "dev",
});

await app.RunAsync();

/// <summary>Потрібен для WebApplicationFactory в інтеграційних тестах.</summary>
public partial class Program
{
    protected Program()
    {
    }
}
