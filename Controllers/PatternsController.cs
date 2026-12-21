using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stitchcraft.Api.DTOs;
using Stitchcraft.Api.Entities;
using Stitchcraft.Api.Repositories;
using Stitchcraft.Api.Helpers;

namespace Stitchcraft.Api.Controllers;

[Authorize]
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

    // The user id is in the "sub" claim of the JWT
    private int GetUserId() => int.Parse(User.FindFirstValue("sub")!);

    // ---------- GET ----------

    // GET /api/patterns
    [HttpGet]
    public async Task<ActionResult<List<PatternDto>>> GetAll()
    {
        var patterns = await _patterns.GetAllForUserAsync(GetUserId());

        var result = patterns.Select(p => new PatternDto
        {
            Id = p.Id,
            Title = p.Title,
            Craft = p.Craft,
            Category = p.Category,
            Yarn = p.Yarn,
            HookSize = p.HookSize,
            CreatedAt = p.CreatedAt
        }).ToList();

        return Ok(result);
    }

    // GET /api/patterns/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatternDetailDto>> GetById(int id)
    {
        var pattern = await _patterns.GetByIdAsync(id, GetUserId());
        // 404 also for other people's patterns, so ids can't be guessed
        if (pattern is null) return NotFound();
        
        var dto = ToDetailDto(pattern);

        // The edit form needs to know if the rows can be changed
        dto.HasProjects = await _patterns.HasProjectsAsync(pattern.Id);

        return Ok(dto);
    }

    // ---------- CREATE ----------

    // POST /api/patterns
    [HttpPost]
    public async Task<ActionResult<PatternDetailDto>> Create(CreatePatternDto dto)
    {
        var rows = CleanRows(dto.Rows);
        // Headings alone aren't a pattern, there must be something to tick
        if (!rows.Any(r => !RowText.IsHeading(r)))
            return BadRequest(new { errors = new[] { "Add at least one row (not only headings)." } });

        if (!TryCleanUrl(dto.SourceUrl, out var sourceUrl))
            return BadRequest(new { errors = new[] { "The link must start with http:// or https://" } });
        var pattern = new Pattern
        {
            UserId = GetUserId(),
            Title = dto.Title.Trim(),
            Craft = dto.Craft,
            Category = dto.Category,
            Yarn = dto.Yarn,
            HookSize = dto.HookSize,
            Description = dto.Description,
            SourceUrl = sourceUrl,
            Rows = rows.Select((text, index) => new PatternRow
            {
                RowNumber = index + 1,
                Instruction = text
            }).ToList()
        };

        await _patterns.AddAsync(pattern);

        _logger.LogInformation("Pattern {PatternId} created by user {UserId}", pattern.Id, pattern.UserId);

        return CreatedAtAction(nameof(GetById), new { id = pattern.Id }, ToDetailDto(pattern));
    }

    // ---------- UPDATE ----------

    // PUT /api/patterns/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePatternDto dto)
    {
        var pattern = await _patterns.GetByIdAsync(id, GetUserId());
        if (pattern is null) return NotFound();

        var rows = CleanRows(dto.Rows);
        // Headings alone aren't a pattern, there must be something to tick
        if (!rows.Any(r => !RowText.IsHeading(r)))
            return BadRequest(new { errors = new[] { "Add at least one row (not only headings)." } });

        // Only touch the rows if they actually changed
        var oldRows = pattern.Rows.OrderBy(r => r.RowNumber).Select(r => r.Instruction);
        var rowsChanged = !rows.SequenceEqual(oldRows);

        if (rowsChanged && await _patterns.HasProjectsAsync(id))
        {
            return Conflict(new
            {
                errors = new[] { "This pattern is used in a project, so the rows can't be changed. You can still change the title and info." }
            });
        }

        pattern.Title = dto.Title.Trim();
        pattern.Craft = dto.Craft;
        pattern.Category = dto.Category;
        pattern.Yarn = dto.Yarn;
        pattern.HookSize = dto.HookSize;
        pattern.Description = dto.Description;
        pattern.SourceUrl = dto.SourceUrl;
        pattern.UpdatedAt = DateTime.UtcNow;

        await _patterns.UpdateAsync(pattern, rowsChanged ? rows : null);

        _logger.LogInformation("Pattern {PatternId} updated", id);

        return NoContent();
    }
    // ---------- DELETE ----------

    // DELETE /api/patterns/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // You can only delete your own patterns
        var pattern = await _patterns.GetByIdAsync(id, GetUserId());
        if (pattern is null) return NotFound();

        await _patterns.DeleteAsync(pattern);

        _logger.LogInformation("Pattern {PatternId} deleted", id);

        return NoContent();
    }

    // ---------- HELPERS ----------

    // Patterns are often pasted, so trim spaces and skip empty lines
    private static List<string> CleanRows(List<string> rows) =>
        rows.Select(r => r.Trim()).Where(r => r != "").ToList();

    private static PatternDetailDto ToDetailDto(Pattern p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        Craft = p.Craft,
        Category = p.Category,
        Yarn = p.Yarn,
        HookSize = p.HookSize,
        Description = p.Description,
        SourceUrl = p.SourceUrl,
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

    // Only real web links (http/https) are allowed.
    // Returns true if the link is OK; empty becomes null.
    private static bool TryCleanUrl(string? input, out string? url)
    {
        url = null;
        if (string.IsNullOrWhiteSpace(input)) return true;

        if (Uri.TryCreate(input.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            url = uri.ToString();
            return true;
        }
        return false;
    }
}
