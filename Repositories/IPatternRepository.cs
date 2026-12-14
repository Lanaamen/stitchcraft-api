using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Repositories;

public interface IPatternRepository
{
    Task<List<Pattern>> GetAllForUserAsync(int userId);
}
