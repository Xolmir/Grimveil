// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Companion.Infrastructure;

public class Database : IdentityDbContext<IdentityUser>
{
    public Database(DbContextOptions<Database> options) : base(options) { }
    protected Database(DbContextOptions options) : base(options) { }

    public DbSet<Run> Runs => Set<Run>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Run>().HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.PlayerId);
        builder.Entity<Run>().HasIndex(x => new { x.PlayerId, x.PlayedAt });
    }
}

// A separate context keeps SQLite migrations and their snapshot intact.
public sealed class PostgresDatabase(DbContextOptions<PostgresDatabase> options) : Database(options);

public sealed class PostgresDesignFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<PostgresDatabase>
{
    public PostgresDatabase CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<PostgresDatabase>().UseNpgsql().Options);
}
