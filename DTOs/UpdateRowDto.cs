namespace Stitchcraft.Api.DTOs;

// true = ticked, false = unticked (if you tick the wrong row by mistake)
public class UpdateRowDto
{
    public bool IsDone { get; set; }
}
