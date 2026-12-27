// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Domain;

namespace Companion.Application;

public record RunDto(Guid Id, string Player, string Hero, int Floor, int Kills,
    int Seconds, bool Won, bool Practice, DateTime PlayedAt);
public record Summary(int Games, int Wins, int Highest, int Kills);
public interface IScoreRepository
{
    Task<bool> Insert(Run run);
    Task<RunDto[]> Recent(string? playerId);
    Task<Summary> Stats(string playerId);
    Task<RunDto[]> Leaders();
    Task<bool> Remove(Guid id);
}

public sealed class Scores(IScoreRepository repository)
{
    public async Task<bool> Record(string player, Result input)
    {
        if (GameRules.Check(input) is string error) throw new ArgumentException(error);
        return await repository.Insert(new Run
        {
            Id = input.Id,
            PlayerId = player,
            Hero = input.Hero,
            Floor = input.Floor,
            Kills = input.Kills,
            Seconds = input.Seconds,
            Won = input.Won,
            Practice = input.Practice,
            PlayedAt = DateTime.UtcNow
        });
    }
    public Task<RunDto[]> History(string player) => repository.Recent(player);
    public Task<RunDto[]> AdminHistory() => repository.Recent(null);
    public Task<RunDto[]> Leaders() => repository.Leaders();
    public Task<Summary> Stats(string player) => repository.Stats(player);
    public Task<bool> Remove(Guid id) => repository.Remove(id);
}
