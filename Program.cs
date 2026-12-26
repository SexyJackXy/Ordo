using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Data;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "web"
});

// Controller aktivieren
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Datenbankverbindung registrieren
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<Services.SeatValidation>();

var app = builder.Build();

// Statische Dateien bereitstellen
app.UseDefaultFiles();
app.UseStaticFiles();

// Controller registrieren
app.MapControllers();

// Test-Endpunkt
app.MapGet("/test", () => "AETRA Backend funktioniert!");

// Anwendung starten
app.Run();