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
            Category = p.Pattern.Category,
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
            RowProgress = BuildRowProgress(pattern.Rows)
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

    // Builds the row list from the pattern, one round per repeat:
    // "Sleeves – 1 of 2", its rows, "Sleeves – 2 of 2", its rows.
    // Row numbers start over at 1 in every round.
    private static ProjectDetailDto ToDetailDto(Project p)
    {
        var progress = p.RowProgress.ToDictionary(r => (r.PatternRowId, r.Repeat));
        var rows = new List<ProjectRowDto>();

        // Split the pattern into sections first
        var sections = new List<(string? Title, int Repeat, List<PatternRow> Rows)>
        {
            (null, 1, new List<PatternRow>())
        };
        foreach (var row in p.Pattern.Rows.OrderBy(r => r.RowNumber))
        {
            if (RowText.IsHeading(row.Instruction))
                sections.Add((RowText.HeadingTitle(row.Instruction), RowText.RepeatCount(row.Instruction), new List<PatternRow>()));
            else
                sections[^1].Rows.Add(row);
        }

        foreach (var section in sections)
        {
            for (var r = 1; r <= section.Repeat; r++)
            {
                if (section.Title is not null)
                {
                    rows.Add(new ProjectRowDto
                    {
                        IsHeading = true,
                        Instruction = section.Repeat > 1
                            ? $"{section.Title} – {r} of {section.Repeat}"
                            : section.Title
                    });
                }

                var number = 0;
                foreach (var row in section.Rows)
                {
                    var count = RowText.RowCount(row.Instruction);
                    var text = RowText.WithoutPrefix(row.Instruction);

                    // "Rows 4-46: sc around" becomes Row 4, Row 5 … Row 46, all "sc around"
                    for (var k = 1; k <= count; k++)
                    {
                        if (!progress.TryGetValue((row.Id, (r - 1) * count + k), out var rp)) continue;
                        number++;
                        rows.Add(new ProjectRowDto
                        {
                            RowProgressId = rp.Id,
                            RowNumber = number,
                            Instruction = text,
                            IsDone = rp.IsDone
                        });
                    }
                }
            }
        }

        return new ProjectDetailDto
        {
            Id = p.Id,
            PatternId = p.PatternId,
            PatternTitle = p.Pattern.Title,
            Category = p.Pattern.Category,
            IsFinished = p.IsFinished,
            DoneRows = p.RowProgress.Count(r => r.IsDone),
            TotalRows = p.RowProgress.Count,
            Rows = rows
        };
    }

    // One checkbox per round. A range row ("Rows 4-46") gives one box per round,
    // and a repeated section ("# Sleeves x2") gives a whole new set of boxes.
    // Repeat = "which time this row appears": 1, 2, 3...
    private static List<RowProgress> BuildRowProgress(IEnumerable<PatternRow> patternRows)
    {
        var result = new List<RowProgress>();
        var sectionRows = new List<PatternRow>();
        var sectionRepeat = 1;

        void AddSection()
        {
            for (var r = 1; r <= sectionRepeat; r++)
                foreach (var row in sectionRows)
                {
                    var count = RowText.RowCount(row.Instruction);
                    for (var k = 1; k <= count; k++)
                        result.Add(new RowProgress
                        {
                            PatternRowId = row.Id,
                            Repeat = (r - 1) * count + k,
                            IsDone = false
                        });
                }
            sectionRows.Clear();
        }

        foreach (var row in patternRows.OrderBy(r => r.RowNumber))
        {
            if (RowText.IsHeading(row.Instruction))
            {
                AddSection();
                sectionRepeat = RowText.RepeatCount(row.Instruction);
            }
            else
            {
                sectionRows.Add(row);
            }
        }
        AddSection();

        return result;
    }
}
