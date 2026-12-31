// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Security.Cryptography;
using Companion.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Companion.Infrastructure;

public static class Seed
{
    public static async Task Initialize(IServiceProvider services, IConfiguration config, string local)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<Database>();
        await db.Database.MigrateAsync();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        foreach (string role in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(role)) Ensure(await roles.CreateAsync(new(role)));
        if (db.Database.IsNpgsql() || await users.Users.AnyAsync()) return;
        await using var tx = await db.Database.BeginTransactionAsync();
        var credentials = new List<string>();
        foreach (var (name, role, floor, kills, seconds) in new[]{
            ("Vaelis","Admin",20,65,239),("Selin","User",17,54,201),
            ("Riven","User",20,67,216),("Korin","User",13,40,156)})
        {
            var user = new IdentityUser(name);
            string password = config[$"Demo:{role}Password"] is { Length: > 0 } preset
                ? preset : Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)) + "aA1!";
            Ensure(await users.CreateAsync(user, password));
            Ensure(await users.AddToRoleAsync(user, role));
            if (string.IsNullOrEmpty(config[$"Demo:{role}Password"])) credentials.Add($"{role}   {name}   {password}");
            for (int i = 0; i < 3; i++)
                db.Runs.Add(new Run
                {
                    Id = Guid.NewGuid(),
                    PlayerId = user.Id,
                    Hero = i % 2 == 0 ? "Knight" : "Hunter",
                    Floor = floor - i * 4,
                    Kills = kills - i * 13,
                    Seconds = seconds - i * 38,
                    Won = floor == 20 && i == 0,
                    PlayedAt = DateTime.UtcNow.AddHours(-i * 10 - floor)
                });
        }
        await db.SaveChangesAsync();
        await File.WriteAllLinesAsync(Path.Combine(local, "demo.txt"), credentials);
        await tx.CommitAsync();
    }
    static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}
