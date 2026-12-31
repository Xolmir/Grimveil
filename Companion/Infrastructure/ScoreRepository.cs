// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Application;
using Companion.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Companion.Infrastructure;

public sealed class ScoreRepository(Database db) : IScoreRepository
{
    public async Task<bool> Insert(Run run)
    {
        if (db.Runs.Local.Any(r => r.Id == run.Id)) return false;
        db.Runs.Add(run);
        try { await db.SaveChangesAsync(); return true; }
        catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 }
            or Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(run).State = EntityState.Detached;
            return false;
        }
    }

    IQueryable<RunDto> Project(IQueryable<Run> runs) =>
        from run in runs
        join user in db.Users on run.PlayerId equals user.Id
        select new RunDto(run.Id, user.UserName!, run.Hero, run.Floor, run.Kills,
            run.Seconds, run.Won, run.Practice, run.PlayedAt);

    public Task<RunDto[]> Recent(string? playerId) => Project(db.Runs
        .Where(x => playerId == null || x.PlayerId == playerId)
        .OrderByDescending(x => x.PlayedAt).Take(50)).ToArrayAsync();

    public async Task<Summary> Stats(string playerId) =>
        await db.Runs.Where(x => x.PlayerId == playerId && !x.Practice)
            .GroupBy(x => x.PlayerId)
            .Select(g => new Summary(g.Count(), g.Count(x => x.Won), g.Max(x => x.Floor), g.Sum(x => x.Kills)))
            .FirstOrDefaultAsync() ?? new(0, 0, 0, 0);

    public Task<RunDto[]> Leaders()
    {
        var ranked = db.Runs.Where(x => !x.Practice);
        var best = ranked.GroupBy(x => x.PlayerId).Select(g => g.OrderByDescending(x => x.Won)
            .ThenByDescending(x => x.Floor).ThenBy(x => x.Seconds).ThenBy(x => x.Id).First().Id);
        return Project(ranked.Where(x => best.Contains(x.Id)).OrderByDescending(x => x.Won)
            .ThenByDescending(x => x.Floor).ThenBy(x => x.Seconds).ThenBy(x => x.Id).Take(20)).ToArrayAsync();
    }
    public async Task<bool> Remove(Guid id) => await db.Runs.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
