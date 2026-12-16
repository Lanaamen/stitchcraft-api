using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Repositories;

public interface IPatternRepository
{
    Task<List<Pattern>> GetAllForUserAsync(int userId);
    Task<Pattern?> GetByIdAsync(int id, int userId);
    Task AddAsync(Pattern pattern);
    Task<bool> HasProjectsAsync(int patternId);
    Task UpdateAsync(Pattern pattern, List<string>? newRows);
    Task DeleteAsync(Pattern pattern);
}
