using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.DTOs;

// One pattern with all its rows
public class PatternDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public CraftType Craft { get; set; }
    public PatternCategory Category { get; set; }
    public string? Yarn { get; set; }
    public string? HookSize { get; set; }
    public string? Description { get; set; }
    public string? SourceUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PatternRowDto> Rows { get; set; } = new();
    // True when someone has started this pattern, then the rows are locked
    public bool HasProjects { get; set; }
}
