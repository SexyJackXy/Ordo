using Microsoft.AspNetCore.Mvc;
using DataManipulator;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class OnLoadController : ControllerBase
{
    private readonly ImportData _importData;

    public OnLoadController(IConfiguration configuration)
    {
        _importData = new ImportData(configuration.GetConnectionString("DefaultConnection")!);
    }

    [HttpGet]
    public async Task<IActionResult> GetData()
    {
        return Ok(await _importData.LoadVehiclesAsync());
    }
}