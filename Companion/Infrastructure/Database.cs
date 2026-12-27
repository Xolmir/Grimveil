// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Companion.Infrastructure;

public sealed class Database(DbContextOptions<Database> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Run> Runs => Set<Run>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Run>().HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.PlayerId);
        builder.Entity<Run>().HasIndex(x => new { x.PlayerId, x.PlayedAt });
    }
}
