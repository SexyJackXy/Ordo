# AETRA
#### A => Administration
#### E => Einsatzkräften
#### T => Technik
#### R => Ressourcen
#### A => Aufgaben

---
AETRA ist eine ASP.NET-Core-Web-App (C#) mit SQL Server und Entity Framework Core.
Das Backend liefert gleichzeitig die statischen HTML-Seiten aus (`wwwroot`). Ein separates Frontend-Projekt gibt es nicht.

---
### Projektstruktur
```
AETRA/
├── Program.cs                 Startpunkt: Services, DB, Routing
├── Backend.csproj             Projektdatei (NuGet-Pakete, .NET-Version)
├── appsettings.json           Konfiguration, u. a. DB-Connection-String
├── Backend.http               Test-Requests für VS Code / Visual Studio
├── README.md                  Kurzbeschreibung
│
├── Models/                    Datenmodell (= DB-Tabellen)
│   ├── Vehicle.cs             Vehicle, Seat, Requirement, SeatingRequirement, VehicleTyp
│   └── Benutzer.cs            Benutzer (Name, E-Mail, ErstelltAm)
│
├── Data/
│   └── AppDbContext.cs        Brücke zur DB (DbSets für alle Tabellen)
│
├── Controllers/               API-Endpunkte
│   ├── VehiclesController.cs  /api/vehicles (GET, GET {id}, POST, DELETE) inkl. DTOs
│   └── BenutzerController.cs  /api/benutzer (GET, POST)
│
├── Migrations/                EF-Core-Migrationen (Verlauf des DB-Schemas)
│   ├── ..._InitialCreate      Tabelle Benutzer
│   └── ..._AddVehicles        Vehicles, Seats, Requirements, SeatingRequirement
│
├── Services/                  leer (für spätere Geschäftslogik vorgesehen)
├── Properties/
│   └── launchSettings.json    Ports/Startprofile fürs lokale Debuggen
│
└── wwwroot/                   Frontend (wird 1:1 ausgeliefert)
    ├── index.html             Startseite mit Button "Starte Einrichtung"
    ├── register.html          Benutzer registrieren
    ├── creatVehicle.html      Fahrzeug anlegen
    ├── css/
    │   ├── frame.css          Header/Layout
    │   ├── setup.css          Formulare
    │   └── index.css          Startseite
    └── Img/                   Icons (home, person, plus)
```
