namespace Stitchcraft.Api.Settings;

// Holds the JWT settings from the "Jwt" section in appsettings.json.
// The Key comes from user secrets locally and from Jwt__Key on Render.
public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
}
