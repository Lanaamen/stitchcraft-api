using System.ComponentModel.DataAnnotations;
using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.DTOs;

// Same fields as when you create a pattern
public class UpdatePatternDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public CraftType Craft { get; set; }

    [StringLength(100)]
    public string? Yarn { get; set; }

    [StringLength(50)]
    public string? HookSize { get; set; }

    public string? Description { get; set; }
    [StringLength(500)]
    public string? SourceUrl { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Add at least one row.")]
    public List<string> Rows { get; set; } = new();
    // EnumDataType stops numbers that aren't in the list, like 99
    [EnumDataType(typeof(PatternCategory))]
    public PatternCategory Category { get; set; }
}
