using Stitchcraft.Api.Entities;
namespace Stitchcraft.Api.DTOs;

// One project in a list, just enough for a card, no rows
public class ProjectDto
{
    public int Id { get; set; }
    public string PatternTitle { get; set; } = string.Empty;
    public PatternCategory Category { get; set; }
    public int DoneRows { get; set; }
    public int TotalRows { get; set; }
    public DateTime LastOpenedAt { get; set; }
    public bool IsFinished { get; set; }
}
