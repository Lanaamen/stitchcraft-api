namespace Stitchcraft.Api.Entities;

// Keeps track of whether a row is done in a project.
// Kept apart from PatternRow, so the same pattern can be started again as a new project.
public class RowProgress
{
    public int Id { get; set; }
    // The project the progress belongs to
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    // The row in the pattern that the progress is for
    public int PatternRowId { get; set; }
    public PatternRow PatternRow { get; set; } = null!;
    public bool IsDone { get; set; }
    // When the row was ticked off, empty if not done
    public DateTime? CompletedAt { get; set; }
}
