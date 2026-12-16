using System.ComponentModel.DataAnnotations;

namespace Stitchcraft.Api.DTOs;

public class CreateProjectDto
{
    [Range(1, int.MaxValue)] // Ids start at 1, so 0 or a negative id is a mistake
    public int PatternId { get; set; }
}
