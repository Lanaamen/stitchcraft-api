namespace Stitchcraft.Api.Entities;

// A pattern the user has started working on
public class Project
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    // The pattern the project follows
    public int PatternId { get; set; }
    public Pattern Pattern { get; set; } = null!;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastOpenedAt { get; set; } = DateTime.UtcNow;
    public bool IsFinished { get; set; }
    // Which rows are done in this project
    public List<RowProgress> RowProgress { get; set; } = new();
}
