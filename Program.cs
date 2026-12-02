var builder = WebApplication.CreateBuilder(args);

// Controller aktivieren
builder.Services.AddControllers();

var app = builder.Build();

// Statische HTML- und CSS-Dateien bereitstellen
app.UseDefaultFiles();
app.UseStaticFiles();

// API-Endpunkte registrieren
app.MapControllers();

// Test-Endpunkt
app.MapGet("/test", () => "Backend funktioniert!");

app.Run();