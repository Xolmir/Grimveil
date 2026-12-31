// SPDX-License-Identifier: MIT
using Companion.Application;
using Companion.Domain;
using Companion.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using Xunit;

public class CacheTests
{
    [Fact]
    public async Task OnlyAnonymousLeaderboardCanBeSharedAndWritesInvalidateIt()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new Database(new DbContextOptionsBuilder<Database>().UseSqlite(connection).Options);
        await db.Database.MigrateAsync();
        var user = new IdentityUser("Runner");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var scores = new Scores(new ScoreRepository(db));
        RunsController Controller()
        {
            var http = new DefaultHttpContext();
            http.Response.Headers.CacheControl = "private, no-store";
            return new(scores, cache) { ControllerContext = new() { HttpContext = http } };
        }
        var guest = Controller();
        Assert.Empty(await guest.Leaders());
        Assert.Contains("stale-if-error", guest.Response.Headers["Vercel-CDN-Cache-Control"].ToString());
        foreach (var header in new[] { "Authorization", "Cookie" })
        {
            var request = Controller();
            request.Request.Headers[header] = "test";
            await request.Leaders();
            Assert.False(request.Response.Headers.ContainsKey("Vercel-CDN-Cache-Control"));
            Assert.Equal("private, no-store", request.Response.Headers.CacheControl.ToString());
        }
        var player = Controller();
        player.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", user.Id)], "test"));
        var id = Guid.NewGuid();
        Assert.IsType<NoContentResult>(await player.Record(new Result(id, "Knight", 20, 6, 50, true, false)));
        Assert.Equal(id, Assert.Single(await Controller().Leaders()).Id);
        Assert.IsType<NoContentResult>(await player.Delete(id));
        Assert.Empty(await Controller().Leaders());
    }
}
