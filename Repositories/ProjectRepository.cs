using Microsoft.EntityFrameworkCore;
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

    // Gets a project with its pattern and every RowProgress with its PatternRow. 
    // Returns null if the id doesn't exist OR belongs to someone else
    public async Task<Project?> GetByIdAsync(int id, int userId)
    {
        return await _context.Projects
            .Include(p => p.Pattern)
                .ThenInclude(pt => pt.Rows)
            .Include(p => p.RowProgress)
                .ThenInclude(r => r.PatternRow)
            // Two lists at once: fetch them in separate queries instead of
            // one big joined one, where every row is multiplied by every other
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
    }

    // All the user's projects, the one opened most recently first
    // so the home page can just take the first unfinished one
    public async Task<List<Project>> GetAllForUserAsync(int userId)
    {
        return await _context.Projects
            .Include(p => p.Pattern)
            .Include(p => p.RowProgress)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.LastOpenedAt)
            .ToListAsync();
    }

    // Saves the project and all its RowProgress in one go
    public async Task AddAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
    }

    // Deletes the project and its ticked rows.
    public async Task DeleteAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
