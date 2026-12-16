using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Repositories;

public interface IProjectRepository
{
    Task AddAsync(Project project);
}
