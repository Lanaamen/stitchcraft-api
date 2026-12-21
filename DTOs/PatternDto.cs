using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.DTOs;

// What the web gets for each pattern in the list (no rows, no user)
public class PatternDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public CraftType Craft { get; set; }
    public PatternCategory Category { get; set; }
    public string? Yarn { get; set; }
    public string? HookSize { get; set; }
    public DateTime CreatedAt { get; set; }
}
