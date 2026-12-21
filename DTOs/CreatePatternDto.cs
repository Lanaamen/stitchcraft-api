using System.ComponentModel.DataAnnotations;
using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.DTOs;

// What the web sends when a new pattern is created
public class CreatePatternDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public CraftType Craft { get; set; } // "Crochet" or "Knit"
    public PatternCategory Category { get; set; } // "Amigurumi", "Clothing", etc.

    [StringLength(100)]
    public string? Yarn { get; set; }

    [StringLength(50)]
    public string? HookSize { get; set; }

    public string? Description { get; set; }
    [StringLength(500)]
    public string? SourceUrl { get; set; }

    // One string per row, in order
    [Required]
    [MinLength(1, ErrorMessage = "Add at least one row.")]
    public List<string> Rows { get; set; } = new();
}
