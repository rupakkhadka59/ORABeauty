using Microsoft.AspNetCore.Mvc;

namespace ORABeauty.API.Controllers;

// [ApiController] → tells .NET this class handles API requests
// [Route("api/[controller]")] → URL will be /api/health
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    // GET /api/health
    [HttpGet]
    public IActionResult Check()
    {
        return Ok(new
        {
            status = "ORA Beauty API is running ✅",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }
}