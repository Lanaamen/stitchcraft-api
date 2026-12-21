using Microsoft.EntityFrameworkCore;
using Stitchcraft.Api.Data;
using Stitchcraft.Api.Entities;
using Stitchcraft.Api.Repositories;

namespace Stitchcraft.Api.Tests;

// ---------- PATTERN REPOSITORY ----------
// The most important rule in the app: you only ever see your own patterns

public class PatternRepositoryTests
{
    private const int Lana = 1;
    private const int Someone = 2;

    // A fresh database in memory for every test, so tests can't affect each other
    private static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    // Two of Lana's patterns and one that belongs to someone else
    private static async Task<AppDbContext> DbWithPatterns()
    {
        var db = NewDb();
        db.Patterns.AddRange(
            new Pattern { Title = "Bunny", Craft = CraftType.Crochet, UserId = Lana },
            new Pattern { Title = "Scarf", Craft = CraftType.Knit, UserId = Lana },
            new Pattern { Title = "Secret bear", Craft = CraftType.Crochet, UserId = Someone }
        );
        await db.SaveChangesAsync();
        return db;
    }

    // ---------- THE LIST ----------

    [Fact]
    public async Task List_only_has_my_own_patterns()
    {
        var db = await DbWithPatterns();
        var repo = new PatternRepository(db);

        var mine = await repo.GetAllForUserAsync(Lana);

        Assert.Equal(2, mine.Count());
        Assert.All(mine, p => Assert.Equal(Lana, p.UserId));
        Assert.DoesNotContain(mine, p => p.Title == "Secret bear");
    }

    // ---------- ONE PATTERN ----------

    [Fact]
    public async Task I_can_open_my_own_pattern()
    {
        var db = await DbWithPatterns();
        var repo = new PatternRepository(db);
        var bunny = await db.Patterns.SingleAsync(p => p.Title == "Bunny");

        var found = await repo.GetByIdAsync(bunny.Id, Lana);

        Assert.NotNull(found);
        Assert.Equal("Bunny", found.Title);
    }

    // Even with the right id, someone else's pattern comes back as nothing (the API turns that into 404)
    [Fact]
    public async Task I_cannot_open_someone_elses_pattern()
    {
        var db = await DbWithPatterns();
        var repo = new PatternRepository(db);
        var bear = await db.Patterns.SingleAsync(p => p.Title == "Secret bear");

        var found = await repo.GetByIdAsync(bear.Id, Lana);

        Assert.Null(found);
    }
}
