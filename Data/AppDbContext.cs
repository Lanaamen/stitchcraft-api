using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stitchcraft.Api.Entities;

namespace Stitchcraft.Api.Data;

// The database context. Inherits from IdentityDbContext so the Identity tables
// (users, roles, logins) are created together with the app's own tables.
// Uses int as id for users and roles.
public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Pattern> Patterns => Set<Pattern>();
    public DbSet<PatternRow> PatternRows => Set<PatternRow>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<RowProgress> RowProgress => Set<RowProgress>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Pattern: belongs to a user, deleted together with the user
        builder.Entity<Pattern>(entity =>
        {
            entity.Property(p => p.Title).HasMaxLength(200).IsRequired();
            entity.Property(p => p.SourceUrl).HasMaxLength(500);
            // Saves the enum as text ("Crochet"/"Knit") so the database is easier to read
            entity.Property(p => p.Craft).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(p => p.User)
                .WithMany(u => u.Patterns)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PatternRow: belongs to a pattern, deleted together with the pattern
        builder.Entity<PatternRow>(entity =>
        {
            entity.Property(r => r.Instruction).IsRequired();

            entity.HasOne(r => r.Pattern)
                .WithMany(p => p.Rows)
                .HasForeignKey(r => r.PatternId)
                .OnDelete(DeleteBehavior.Cascade);

            // A row number can only appear once in each pattern
            entity.HasIndex(r => new { r.PatternId, r.RowNumber }).IsUnique();
        });

        // Project: belongs to a user and a pattern, deleted together with either of them
        builder.Entity<Project>(entity =>
        {
            entity.HasOne(p => p.User)
                .WithMany(u => u.Projects)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Pattern)
                .WithMany(pt => pt.Projects)
                .HasForeignKey(p => p.PatternId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // RowProgress: belongs to a project and a row, deleted together with either of them
        builder.Entity<RowProgress>(entity =>
        {
            entity.HasOne(rp => rp.Project)
                .WithMany(p => p.RowProgress)
                .HasForeignKey(rp => rp.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rp => rp.PatternRow)
                .WithMany()
                .HasForeignKey(rp => rp.PatternRowId)
                .OnDelete(DeleteBehavior.Cascade);

            // Each row can have one progress entry per project AND per repeat,
            // so a sleeve row can be ticked separately for sleeve 1 and sleeve 2
            entity.HasIndex(rp => new { rp.ProjectId, rp.PatternRowId, rp.Repeat }).IsUnique();

            entity.Property(rp => rp.Repeat).HasDefaultValue(1);
        });
    }
}
