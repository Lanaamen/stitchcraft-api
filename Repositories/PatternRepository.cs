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

    // Gets the logged-in user's patterns, newest first.
    public async Task<List<Pattern>> GetAllForUserAsync(int userId)
    {
        return await _context.Patterns
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    // Gets one pattern with its rows in order (row 1, 2, 3...).
    // Returns null if the id doesn't exist OR belongs to someone else
    public async Task<Pattern?> GetByIdAsync(int id, int userId)
    {
        return await _context.Patterns
            .Include(p => p.Rows.OrderBy(r => r.RowNumber))
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
    }

    // True if someone has started a project from this pattern.
    // Each ticked row in a project points to a PatternRow, so if the rows
    // were replaced, the project's progress would be deleted with them.
    public async Task<bool> HasProjectsAsync(int patternId)
    {
        return await _context.Projects.AnyAsync(p => p.PatternId == patternId);
    }

    // Saves a new pattern. EF saves the rows in the same go
    public async Task AddAsync(Pattern pattern)
    {
        _context.Patterns.Add(pattern);
        await _context.SaveChangesAsync();
    }

    // Saves changes to a pattern.
    // newRows = null → only title/yarn/etc. changed, the rows stay.
    // newRows = a list → the old rows are deleted and replaced with these.
    public async Task UpdateAsync(Pattern pattern, List<string>? newRows)
    {
        // Everything below either succeeds together or is undone together.
        // Without this, a crash halfway could leave a pattern with no rows.
        await using var transaction = await _context.Database.BeginTransactionAsync();

        if (newRows is not null)
        {
            // Delete first and save, THEN add the new ones. The database only
            // allows one "row 1" per pattern, so old and new row 1 can't exist
            // at the same time.
            _context.PatternRows.RemoveRange(pattern.Rows);
            await _context.SaveChangesAsync();

            // Number the rows from 1 in the order they were written
            pattern.Rows = newRows
                .Select((text, index) => new PatternRow
                {
                    RowNumber = index + 1,
                    Instruction = text
                })
                .ToList();
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    // Deletes the pattern. The database deletes its rows, projects and ticked rows too
    public async Task DeleteAsync(Pattern pattern)
    {
        _context.Patterns.Remove(pattern);
        await _context.SaveChangesAsync();
    }
}
