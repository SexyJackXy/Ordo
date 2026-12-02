using Microsoft.EntityFrameworkCore;
using Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// Controller aktivieren
builder.Services.AddControllers();

// Datenbankverbindung registrieren
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Statische Dateien bereitstellen
app.UseDefaultFiles();
app.UseStaticFiles();

// Controller registrieren
app.MapControllers();

// Test-Endpunkt
app.MapGet("/test", () => "Ordo Backend funktioniert!");

// Anwendung starten
app.Run();