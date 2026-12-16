using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Repositories;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id, int userId);
    Task<List<Project>> GetAllForUserAsync(int userId);
    Task AddAsync(Project project);
    Task DeleteAsync(Project project);
    Task SaveChangesAsync();
}
