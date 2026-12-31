// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Application;
using Microsoft.Extensions.Caching.Memory;
using Companion.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

public record Credentials([Required, RegularExpression(@"^[a-zA-Z0-9_]{3,20}$")] string Name,
    [Required, StringLength(128, MinimumLength = 10)] string Password);
public record Session(string Token, string Role, string Name, string PlayerId, DateTime Expires);

[ApiController, Route("api/auth")]
public class AuthController(UserManager<IdentityUser> users, SymmetricSecurityKey key) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(Credentials input)
    {
        var user = new IdentityUser(input.Name);
        var result = await users.CreateAsync(user, input.Password);
        if (!result.Succeeded) return BadRequest(new { message = "Ad kullanımda veya parola kurallara uymuyor." });
        if (!(await users.AddToRoleAsync(user, "User")).Succeeded)
        {
            await users.DeleteAsync(user);
            return Problem();
        }
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<ActionResult<Session>> Login(Credentials input, [FromQuery] bool device = false)
    {
        var user = await users.FindByNameAsync(input.Name);
        if (user == null || await users.IsLockedOutAsync(user)) return Unauthorized();
        if (!await users.CheckPasswordAsync(user, input.Password))
        {
            await users.AccessFailedAsync(user);
            return Unauthorized();
        }
        await users.ResetAccessFailedCountAsync(user);
        var role = await users.IsInRoleAsync(user, "Admin") ? "Admin" : "User";
        var expires = device ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddHours(2);
        if (device) role = "User";
        var token = new JwtSecurityToken("Grimveil", "Companion",
            [new Claim("sub",user.Id),new Claim("name",user.UserName!),new Claim("role",role),
             new Claim("ver",user.SecurityStamp!)], expires: expires,
             signingCredentials: new(key, SecurityAlgorithms.HmacSha256));
        return new Session(new JwtSecurityTokenHandler().WriteToken(token), role, user.UserName!, user.Id, expires);
    }

    [Authorize, HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var user = await users.FindByIdAsync(User.FindFirstValue("sub")!);
        return user != null && (await users.UpdateSecurityStampAsync(user)).Succeeded ? NoContent() : Problem();
    }
}

[ApiController, Authorize, Route("api")]
public class RunsController(Scores scores, IMemoryCache cache) : ControllerBase
{
    string Player => User.FindFirstValue("sub")!;
    const string Ranking = "public-leaders";

    [AllowAnonymous, HttpGet("leaders")]
    public async Task<RunDto[]> Leaders()
    {
        var rows = await cache.GetOrCreateAsync(Ranking, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
            return scores.Leaders();
        });
        if (!Request.Headers.ContainsKey("Authorization") && !Request.Headers.ContainsKey("Cookie"))
        {
            Response.Headers.CacheControl = "public, max-age=0, must-revalidate";
            Response.Headers["Vercel-CDN-Cache-Control"] =
                "public, s-maxage=900, stale-while-revalidate=3600, stale-if-error=86400";
        }
        return rows!;
    }
    [HttpGet("runs")] public Task<RunDto[]> History() => scores.History(Player);
    [HttpGet("stats")] public Task<Summary> Stats() => scores.Stats(Player);
    [HttpPost("runs")]
    public async Task<IActionResult> Record(Result input)
    {
        if (GameRules.Check(input) is string error) return BadRequest(new { message = error });
        if (!await scores.Record(Player, input)) return Conflict(new { message = "Tur zaten kayıtlı." });
        if (!input.Practice) cache.Remove(Ranking);
        return NoContent();
    }
    [Authorize(Roles = "Admin"), HttpGet("admin/runs")] public Task<RunDto[]> All() => scores.AdminHistory();
    [Authorize(Roles = "Admin"), HttpDelete("admin/runs/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await scores.Remove(id)) return NotFound();
        cache.Remove(Ranking);
        return NoContent();
    }
}
