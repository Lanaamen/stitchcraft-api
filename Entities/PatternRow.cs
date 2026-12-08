namespace Stitchcraft.Api.Entities;

// One row in a pattern, created from one line of the pasted text
public class PatternRow
{
    public int Id { get; set; }
    // The pattern the row belongs to
    public int PatternId { get; set; }
    public Pattern Pattern { get; set; } = null!;
    // The order of the row in the pattern, starting at 1
    public int RowNumber { get; set; }
    // The instruction for the row
    public string Instruction { get; set; } = string.Empty;
}
