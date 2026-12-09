using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Services;

// Creates JWT tokens for logged in users
public interface ITokenService
{
    // Returns the token and the time when it expires
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}
