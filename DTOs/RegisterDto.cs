using System.ComponentModel.DataAnnotations;
namespace Stitchcraft.Api.DTOs;

public class RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;
}
