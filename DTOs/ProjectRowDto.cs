namespace Stitchcraft.Api.DTOs;

// One row in a project: the text from the pattern + whether it's ticked
public class ProjectRowDto
{
    public int RowProgressId { get; set; }
    public int RowNumber { get; set; }
    public string Instruction { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public bool IsHeading { get; set; } // true = a section title, no checkbox
}
