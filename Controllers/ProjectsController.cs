using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stitchcraft.Api.DTOs;
using Stitchcraft.Api.Entities;
using Stitchcraft.Api.Repositories;

namespace Stitchcraft.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projects;
    private readonly IPatternRepository _patterns;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(
        IProjectRepository projects,
        IPatternRepository patterns,
        ILogger<ProjectsController> logger)
    {
        _projects = projects;
        _patterns = patterns;
        _logger = logger;
    }

    // The user id is in the "sub" claim of the JWT
    private int GetUserId() => int.Parse(User.FindFirstValue("sub")!);

    // ---------- GET ----------

    // GET /api/projects
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll()
    {
        var projects = await _projects.GetAllForUserAsync(GetUserId());

        var result = projects.Select(p => new ProjectDto
        {
            Id = p.Id,
            PatternTitle = p.Pattern.Title,
            DoneRows = p.RowProgress.Count(r => r.IsDone),
            TotalRows = p.RowProgress.Count,
            LastOpenedAt = p.LastOpenedAt,
            IsFinished = p.IsFinished
        }).ToList();

        return Ok(result);
    }

    // GET /api/projects/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDetailDto>> GetById(int id)
    {
        var project = await _projects.GetByIdAsync(id, GetUserId());
        if (project is null) return NotFound();

        // Remember when the project was opened, so the home page
        // can show "Continue where you left off" later
        project.LastOpenedAt = DateTime.UtcNow;
        await _projects.SaveChangesAsync();

        return Ok(ToDetailDto(project));
    }

    // ---------- CREATE ----------

    // POST /api/projects
    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectDto dto)
    {
        var userId = GetUserId();

        // GetByIdAsync checks userId, so you can't start a project
        // from someone else's pattern by sending their pattern id
        var pattern = await _patterns.GetByIdAsync(dto.PatternId, userId);
        if (pattern is null) return NotFound();

        var now = DateTime.UtcNow;

        var project = new Project
        {
            UserId = userId,
            PatternId = pattern.Id,
            StartedAt = now,
            LastOpenedAt = now,
            // One unticked box per row in the pattern
            RowProgress = pattern.Rows
                .Select(row => new RowProgress
                {
                    PatternRowId = row.Id,
                    IsDone = false
                })
                .ToList()
        };

        await _projects.AddAsync(project);

        _logger.LogInformation(
            "Project {ProjectId} started from pattern {PatternId} with {RowCount} rows",
            project.Id, pattern.Id, project.RowProgress.Count);

        return Created($"/api/projects/{project.Id}", new { id = project.Id });
    }

    // ---------- TICK A ROW ----------

    // PATCH /api/projects/5/rows/12
    [HttpPatch("{id:int}/rows/{rowProgressId:int}")]
    public async Task<IActionResult> UpdateRow(int id, int rowProgressId, UpdateRowDto dto)
    {
        var project = await _projects.GetByIdAsync(id, GetUserId());
        if (project is null) return NotFound();

        // Look for the row INSIDE this project, so you can't tick a row
        // in someone else's project by guessing a rowProgressId
        var row = project.RowProgress.FirstOrDefault(r => r.Id == rowProgressId);
        if (row is null) return NotFound();

        var now = DateTime.UtcNow;

        row.IsDone = dto.IsDone;
        row.CompletedAt = dto.IsDone ? now : null; // Unticking clears the time

        // Finished when every row is ticked. Unticking one makes it unfinished again.
        project.IsFinished = project.RowProgress.All(r => r.IsDone);
        project.LastOpenedAt = now;

        await _projects.SaveChangesAsync();

        if (project.IsFinished)
            _logger.LogInformation("Project {ProjectId} finished", id);

        return NoContent();
    }

    // ---------- DELETE ----------

    // DELETE /api/projects/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _projects.GetByIdAsync(id, GetUserId());
        if (project is null) return NotFound();

        await _projects.DeleteAsync(project);

        _logger.LogInformation("Project {ProjectId} deleted", id);

        return NoContent();
    }

    // ---------- HELPERS ----------

    private static ProjectDetailDto ToDetailDto(Project p) => new()
    {
        Id = p.Id,
        PatternId = p.PatternId,
        PatternTitle = p.Pattern.Title,
        IsFinished = p.IsFinished,
        DoneRows = p.RowProgress.Count(r => r.IsDone),
        TotalRows = p.RowProgress.Count,
        Rows = p.RowProgress
            .OrderBy(r => r.PatternRow.RowNumber)
            .Select(r => new ProjectRowDto
            {
                RowProgressId = r.Id,
                RowNumber = r.PatternRow.RowNumber,
                Instruction = r.PatternRow.Instruction,
                IsDone = r.IsDone
            })
            .ToList()
    };
}
