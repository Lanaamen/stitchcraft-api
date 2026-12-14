using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stitchcraft.Api.DTOs;
using Stitchcraft.Api.Repositories;

namespace Stitchcraft.Api.Controllers;

[Authorize] // Every endpoint here needs a valid token
[ApiController]
[Route("api/patterns")]
public class PatternsController : ControllerBase
{
    private readonly IPatternRepository _patterns;

    public PatternsController(IPatternRepository patterns)
    {
        _patterns = patterns;
    }

    // Reads the user id from the token ("sub")
    private int GetUserId() => int.Parse(User.FindFirstValue("sub")!);

    // GET /api/patterns
    [HttpGet]
    public async Task<ActionResult<List<PatternDto>>> GetAll()
    {
        var patterns = await _patterns.GetAllForUserAsync(GetUserId());

        // Turn entities into DTOs
        var result = patterns.Select(p => new PatternDto
        {
            Id = p.Id,
            Title = p.Title,
            Craft = p.Craft,
            Yarn = p.Yarn,
            HookSize = p.HookSize,
            CreatedAt = p.CreatedAt
        }).ToList();

        return Ok(result);
    }
}
