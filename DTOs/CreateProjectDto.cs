using System.ComponentModel.DataAnnotations;
using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.DTOs;

public class CreateProjectDto
{
    [Range(1, int.MaxValue)] // Ids start at 1, so 0 or a negative id is a mistake
    public int PatternId { get; set; }
    // EnumDataType stops numbers that aren't in the list, like 99
    [EnumDataType(typeof(PatternCategory))]
    public PatternCategory Category { get; set; }
}
