namespace Stitchcraft.Api.DTOs;

public class PatternRowDto
{
    public int Id { get; set; }
    public int RowNumber { get; set; }
    public string Instruction { get; set; } = string.Empty;
}
