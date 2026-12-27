// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.ComponentModel.DataAnnotations;

namespace Companion.Domain;

public sealed class Run
{
    public Guid Id { get; set; }
    public required string PlayerId { get; set; }
    public required string Hero { get; set; }
    public int Floor { get; set; }
    public int Kills { get; set; }
    public int Seconds { get; set; }
    public bool Won { get; set; }
    public bool Practice { get; set; }
    public DateTime PlayedAt { get; set; }
}

public sealed record Result(Guid Id,
    [Required] string Hero, int Floor, int Kills, int Seconds, bool Won, bool Practice);

public static class GameRules
{
    public static string? Check(Result r)
    {
        if (r.Id == Guid.Empty || r.Hero is not ("Knight" or "Hunter")) return "Geçersiz tur veya karakter.";
        int last = r.Practice ? 3 : 20;
        if (r.Floor < 1 || r.Floor > last || (r.Won && r.Floor != last))
            return "Kat ile oyun sonucu uyuşmuyor.";
        if (r.Kills is < 0 or > 500 || r.Seconds is < 1 or > 86400 || (r.Won && r.Kills == 0))
            return "Süre veya düşman sayısı geçersiz.";
        return null;
    }
}
