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
            // One unticked box per row in the pattern.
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

        // 201 + the new id, so the web can go straight to the project
        return Created($"/api/projects/{project.Id}", new { id = project.Id });
    }
}
