using Data;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers;

public class incomingPostionData
{
    public string Postion { get; set; } = string.Empty;
    public RequirementTyp Requirement { get; set; }
    public string Career { get; set; } = string.Empty;
}

public record outgoingPostionData(int Id, string Name, RequirementTyp Typ, string Carrer);

[ApiController]
[Route("api/[controller]")]
public class PostionController : ControllerBase
{
    private readonly AppDbContext _context;

    public PostionController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Create(incomingPostionData data)
    {
        Console.WriteLine("Name: " + data.Postion);
        Console.WriteLine("Requirement: " + data.Requirement);
        Console.WriteLine("Career: " + data.Career);

        var json = JsonSerializer.Serialize(data);

        return Ok(json);
    }


    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("Controller funktioniert!");
    }
}