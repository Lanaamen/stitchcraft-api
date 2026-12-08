using Microsoft.AspNetCore.Identity;

namespace Stitchcraft.Api.Entities;

// A user of the app. Inherits email, username and password hash from Identity.
public class User : IdentityUser<int>
{
    // All patterns the user has saved
    public List<Pattern> Patterns { get; set; } = new();
    // All projects the user has started
    public List<Project> Projects { get; set; } = new();
}
