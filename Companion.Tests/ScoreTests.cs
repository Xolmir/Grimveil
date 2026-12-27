// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Domain;
using Companion.Infrastructure;
using Companion.Application;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Xunit;

public class ScoreTests
{
    [Theory]
    [InlineData(true, 3, true)]
    [InlineData(true, 4, false)]
    [InlineData(false, 3, false)]
    [InlineData(false, 20, true)]
    public void VictoryRequiresFinalFloor(bool practice, int floor, bool valid)
    {
        Assert.Equal(valid, GameRules.Check(new(Guid.NewGuid(), "Knight", floor, 8, 100, true, practice)) == null);
    }

    [Fact]
    public async Task DuplicateIsIgnoredAndPracticeDoesNotRank()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new Database(new DbContextOptionsBuilder<Database>().UseSqlite(connection).Options);
        await db.Database.MigrateAsync();
        var user = new IdentityUser("Runner");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var service = new Scores(new ScoreRepository(db));
        var run = new Result(Guid.NewGuid(), "Hunter", 3, 9, 33, true, true);
        Assert.True(await service.Record(user.Id, run));
        Assert.False(await service.Record(user.Id, run));
        Assert.Empty(await service.Leaders());
        Assert.Single(await service.History(user.Id));
        Assert.Empty(await service.History("someone-else"));
        Assert.Equal(0, (await service.Stats(user.Id)).Games);
    }

    [Fact]
    public void RejectImpossibleRuns()
    {
        var run = new Result(Guid.NewGuid(), "Mage", 1, 0, 0, false, false);
        Assert.NotNull(GameRules.Check(run));
        Assert.NotNull(GameRules.Check(run with { Hero = "Knight" }));
        Assert.NotNull(GameRules.Check(run with { Hero = "Knight", Seconds = 30, Kills = -1 }));
    }
}
