using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BenutzerController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Benutzer-API funktioniert!");
    }
}