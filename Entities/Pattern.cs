namespace Stitchcraft.Api.Entities;

// A pattern the user has saved in their library
public class Pattern
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public CraftType Craft { get; set; }
    public PatternCategory Category { get; set; }
    public string? Yarn { get; set; }
    public string? HookSize { get; set; }
    public string? Description { get; set; }
    // Where the pattern comes from (optional)
    public string? SourceUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    // The rows of the pattern, in order
    public List<PatternRow> Rows { get; set; } = new();
    // Projects started from this pattern
    public List<Project> Projects { get; set; } = new();
}
