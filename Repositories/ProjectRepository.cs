using Stitchcraft.Api.Data;
using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    // Saves the project and all its RowProgress in one go,
    // since they are in project.RowProgress
    public async Task AddAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
    }
}
