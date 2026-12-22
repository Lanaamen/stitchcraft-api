using Stitchcraft.Api.Entities;
namespace Stitchcraft.Api.DTOs;

// Everything the row tracker page needs in one answer
public class ProjectDetailDto
{
    public int Id { get; set; }
    public int PatternId { get; set; }
    public string PatternTitle { get; set; } = string.Empty;
    public PatternCategory Category { get; set; }
    public bool IsFinished { get; set; }
    public int DoneRows { get; set; }
    public int TotalRows { get; set; }
    public List<ProjectRowDto> Rows { get; set; } = new();
}
