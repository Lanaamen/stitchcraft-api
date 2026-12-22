using System.ComponentModel.DataAnnotations;

namespace Stitchcraft.Api.DTOs;

// What the login form sends. One field for username OR email, so both work
public class LoginDto
{
    [Required]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
