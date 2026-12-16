using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stitchcraft.Api.DTOs;
using Stitchcraft.Api.Entities;
using Stitchcraft.Api.Repositories;

namespace Stitchcraft.Api.Controllers;

[Authorize] // Every endpoint here needs a valid token
[ApiController]
[Route("api/patterns")]
public class PatternsController : ControllerBase
{
    private readonly IPatternRepository _patterns;
    private readonly ILogger<PatternsController> _logger;

    public PatternsController(IPatternRepository patterns, ILogger<PatternsController> logger)
    {
        _patterns = patterns;
        _logger = logger;
    }

    // Reads the user id from the token ("sub")
    private int GetUserId() => int.Parse(User.FindFirstValue("sub")!);

    // GET /api/patterns – all my patterns
    [HttpGet]
    public async Task<ActionResult<List<PatternDto>>> GetAll()
    {
        var patterns = await _patterns.GetAllForUserAsync(GetUserId());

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

    // GET /api/patterns/5 – one pattern with rows
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatternDetailDto>> GetById(int id)
    {
        var pattern = await _patterns.GetByIdAsync(id, GetUserId());

        // Not found, or someone else's → 404 (we don't say which)
        if (pattern is null) return NotFound();

        return Ok(ToDetailDto(pattern));
    }

    // POST /api/patterns – create a pattern with rows
    [HttpPost]
    public async Task<ActionResult<PatternDetailDto>> Create(CreatePatternDto dto)
    {
        // Clean the rows: trim spaces and skip empty lines
        var rows = dto.Rows
            .Select(r => r.Trim())
            .Where(r => r != "")
            .ToList();

        if (rows.Count == 0)
            return BadRequest(new { errors = new[] { "Add at least one row." } });

        var pattern = new Pattern
        {
            UserId = GetUserId(),
            Title = dto.Title.Trim(),
            Craft = dto.Craft,
            Yarn = dto.Yarn,
            HookSize = dto.HookSize,
            Description = dto.Description,
            // Row number = place in the list + 1 (so it starts at 1)
            Rows = rows.Select((text, index) => new PatternRow
            {
                RowNumber = index + 1,
                Instruction = text
            }).ToList()
        };

        await _patterns.AddAsync(pattern);

        _logger.LogInformation("Pattern {PatternId} created by user {UserId}", pattern.Id, pattern.UserId);

        // 201 Created + the address of the new pattern
        return CreatedAtAction(nameof(GetById), new { id = pattern.Id }, ToDetailDto(pattern));
    }

    // Turns an entity into a DTO (used by GetById and Create)
    private static PatternDetailDto ToDetailDto(Pattern p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        Craft = p.Craft,
        Yarn = p.Yarn,
        HookSize = p.HookSize,
        Description = p.Description,
        CreatedAt = p.CreatedAt,
        Rows = p.Rows
            .OrderBy(r => r.RowNumber)
            .Select(r => new PatternRowDto
            {
                Id = r.Id,
                RowNumber = r.RowNumber,
                Instruction = r.Instruction
            }).ToList()
    };
}
