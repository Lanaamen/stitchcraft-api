using Microsoft.EntityFrameworkCore;
using Stitchcraft.Api.Data;
using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Repositories;

public class PatternRepository : IPatternRepository
{
    private readonly AppDbContext _context;

    public PatternRepository(AppDbContext context)
    {
        _context = context;
    }

    // Always filter on userId, so you only get your own patterns
    public async Task<List<Pattern>> GetAllForUserAsync(int userId)
    {
        return await _context.Patterns
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
