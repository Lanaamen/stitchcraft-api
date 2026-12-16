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

    // One pattern with its rows – only if it belongs to the user
    public async Task<Pattern?> GetByIdAsync(int id, int userId)
    {
        return await _context.Patterns
            .Include(p => p.Rows.OrderBy(r => r.RowNumber))
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
    }

    // Saves a new pattern (EF saves the rows at the same time)
    public async Task AddAsync(Pattern pattern)
    {
        _context.Patterns.Add(pattern);
        await _context.SaveChangesAsync();
    }
}
