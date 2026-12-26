using Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Services;
using System.Net;
using System.Text;

namespace Controllers;

public class incomingVehicleData
{
    public string Name { get; set; } = string.Empty;
    public VehicleTyp Typ { get; set; }
    public int NumberOfSeats { get; set; }
}

public record outgoingVehicleData(int Id, string Name, VehicleTyp Typ, int NumberOfSeats);

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly SeatValidation _seatValidation;

    public VehiclesController(AppDbContext context, SeatValidation seatValidation)
    {
        _context = context;
        _seatValidation = seatValidation;
    }

    [HttpGet]
    public async Task<ActionResult<List<outgoingVehicleData>>> GetAll()
    {
        return await _context.Vehicles
            .AsNoTracking()
            .Select(v => new outgoingVehicleData(v.Id, v.Name, v.Typ, v.NumberOfSeats))
            .ToListAsync();
    }

    [HttpGet("html")]
    public async Task<ContentResult> GetAllAsHtml()
    {
        var vehicles = await _context.Vehicles
            .AsNoTracking()
            .OrderBy(v => v.Name)
            .ToListAsync();

        var html = new StringBuilder();

        foreach (var vehicle in vehicles)
        {
            var opta = WebUtility.HtmlEncode(vehicle.Name);
            var type = vehicle.Typ.ToString();
            var engine = $"""
                        <div class="vehicle">
                            <h3 class="opta">{opta}</h3>
                            <div class="person">{opta} Fü</div>
                            <div class="person">{opta} Ma</div>
                            <div class="person">{opta} ATF</div>
                            <div class="person">{opta} ATM</div>
                            <div class="person">{opta} WTF</div>
                            <div class="person" style="margin-bottom:0.4rem;">{opta} WTM</div>
                        </div>
                        """;
            var ladder = $"""
                        <div class="vehicle">
                            <h3 class="opta">{opta}</h3>
                            <div class="person">{opta} Fü</div>
                            <div class="person">{opta} Ma</div>
                            <div class="person" style="margin-bottom:0.4rem;">{opta} Me</div>
                        </div>
                        """;
            var special = $"""
                        <div class="vehicle">
                            <h3 class="opta">{opta}</h3>
                            <div class="person">{opta} Fü</div>
                            <div class="person" style="margin-bottom:0.4rem;">{opta} Ma</div>
                        </div>
                        """;

            switch (type)
            {
                case "Engine":
                    html.Append(engine);
                    break;
                case "Ladder":
                    html.Append(ladder);
                    break;
                case "Special":
                    html.Append(special);
                    break;
            }

        }

        return Content(html.ToString(), "text/html; charset=utf-8");
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<outgoingVehicleData>> GetById(int id)
    {
        var v = await _context.Vehicles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (v is null) return NotFound();

        return new outgoingVehicleData(v.Id, v.Name, v.Typ, v.NumberOfSeats);
    }

    [HttpPost]
    public async Task<ActionResult<outgoingVehicleData>> Create(incomingVehicleData ivd)
    {
        var (isValid, error) = _seatValidation.Validate(ivd.Typ, ivd.NumberOfSeats);
        if (!isValid)
            return BadRequest(error);

        var vehicle = new Vehicle
        {
            Name = ivd.Name,
            Typ = ivd.Typ,
            NumberOfSeats = ivd.NumberOfSeats,
            Seats = Enumerable.Range(1, ivd.NumberOfSeats)
                .Select(n => new Seat { Seatnumber = n })
                .ToList()
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        var result = new outgoingVehicleData(vehicle.Id, vehicle.Name, vehicle.Typ, vehicle.NumberOfSeats);
        return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle is null) return NotFound();

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}