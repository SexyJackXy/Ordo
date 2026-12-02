using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Data;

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

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] Benutzer benutzer)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Benutzer.Add(benutzer);
        await _context.SaveChangesAsync();

        return Redirect("/");
    }
}
