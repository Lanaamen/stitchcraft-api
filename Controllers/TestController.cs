using Microsoft.AspNetCore.Mvc;
using Stitchcraft.Api.Data;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Stitchcraft.Api.Controllers;

// A simple endpoint to check that the API is running and can reach the database.
// Used to test the deploy: Web → API → Neon.
[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<TestController> _logger;

    public TestController(AppDbContext context, ILogger<TestController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET /api/test
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        // Tries to connect to the database, returns true or false
        var databaseConnected = await _context.Database.CanConnectAsync();

        if (!databaseConnected)
        {
            _logger.LogWarning("Test failed: could not connect to the database");
            return StatusCode(503, new { status = "API is running, but the database is not reachable" });
        }

        return Ok(new { status = "Connected", database = "OK" });
    }

    // GET /api/test/me – only works with a valid token
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        // "sub" = the user id we put in the token
        var userId = int.Parse(User.FindFirstValue("sub")!);
        var userName = User.FindFirstValue("name");

        return Ok(new { userId, userName });
    }
}
