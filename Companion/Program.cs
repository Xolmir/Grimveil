// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Companion.Application;
using Companion.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
if (builder.Configuration["urls"] == null) builder.WebHost.UseUrls("http://127.0.0.1:5237");
builder.Configuration.AddJsonFile("appsettings.example.json", optional: false).AddJsonFile("appsettings.json", optional: true).AddEnvironmentVariables().AddCommandLine(args);
var local = Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, ".local")).FullName;
var services = builder.Services;
services.AddDbContext<Database>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Game")
    ?? throw new InvalidOperationException("ConnectionStrings__Game gerekli.")));
services.AddIdentityCore<IdentityUser>(o => o.Password.RequiredLength = 10)
    .AddRoles<IdentityRole>().AddEntityFrameworkStores<Database>();
services.AddScoped<IScoreRepository, ScoreRepository>();
services.AddScoped<Scores>();
// Keep device sessions valid when the local service restarts.
var keyPath = Path.Combine(local, "signing.key");
if (!File.Exists(keyPath))
{
    using var output = new FileStream(keyPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
    output.Write(RandomNumberGenerator.GetBytes(32));
}
var key = new SymmetricSecurityKey(File.ReadAllBytes(keyPath));
services.AddSingleton(key);
services.AddAuthentication("Bearer").AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new()
    {
        ValidIssuer = "Grimveil",
        ValidAudience = "Companion",
        IssuerSigningKey = key,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        NameClaimType = "name",
        RoleClaimType = "role"
    };
    o.Events = new()
    {
        OnTokenValidated = async ctx =>
        {
            var users = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
            var user = await users.FindByIdAsync(ctx.Principal!.FindFirst("sub")!.Value);
            if (user == null || user.SecurityStamp != ctx.Principal.FindFirst("ver")?.Value || await users.IsLockedOutAsync(user))
                ctx.Fail("Oturum kapandı.");
        }
    };
});
services.AddAuthorization();
services.AddControllers();
services.AddProblemDetails();
services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer" });
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", doc)] = [] });
});
var app = builder.Build();
await Seed.Initialize(app.Services, app.Configuration, local);
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
