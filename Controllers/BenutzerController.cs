using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;

namespace Backend.Controllers;

[Route("api/[controller]")]
public class BenutzerController : ControllerBase
{
    private readonly AppDbContext _context;

    public BenutzerController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var benutzer = await _context.Benutzer.ToListAsync();

        return Ok(benutzer);
    }
}