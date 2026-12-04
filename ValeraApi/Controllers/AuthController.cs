using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValeraApi.Data;
using ValeraApi.DTOs;
using ValeraApi.Models;
using ValeraApi.Services;

namespace ValeraApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext context,
    IPasswordHasher<AppUser> passwordHasher,
    TokenService tokenService) : ControllerBase
{
    private const string AccessCookieName = "valera_access";
private const string RefreshCookieName = "valera_refresh";
private static readonly TimeSpan AccessLifetime = TokenService.AccessLifetime;
private static readonly TimeSpan RefreshLifetime = TokenService.RefreshLifetime;

[HttpPost("register")]
public async Task<IActionResult> Register(RegisterRequest request)
{
    var email = request.Email.Trim().ToLowerInvariant();
    if (await context.Users.AnyAsync(user => user.Email == email))
        return Conflict(new { error = "Пользователь с таким email уже зарегистрирован." });

    var user = new AppUser
    {
        Email = email,
        Username = request.Username.Trim(),
        Role = "User"
    };
    user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
    context.Users.Add(user);
    await context.SaveChangesAsync();
    await IssueSessionAsync(user);
    return StatusCode(StatusCodes.Status201Created, new { user = ToUserResponse(user) });
}

[HttpPost("login")]
public async Task<IActionResult> Login(LoginRequest request)
{
    var email = request.Email.Trim().ToLowerInvariant();
    var user = await context.Users.SingleOrDefaultAsync(item => item.Email == email);
    if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
        == PasswordVerificationResult.Failed)
        return Unauthorized(new { error = "Неверный email или пароль." });

    await IssueSessionAsync(user);
    return Ok(new { user = ToUserResponse(user) });
}

[HttpGet("me")]
[Authorize]
public async Task<IActionResult> Me()
{
    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (!int.TryParse(userId, out var id))
        return Unauthorized();

    var user = await context.Users.FindAsync(id);
    return user is null ? Unauthorized() : Ok(new { user = ToUserResponse(user) });
}

[HttpPost("refresh")]
[AllowAnonymous]
public async Task<IActionResult> Refresh()
{
    if (!Request.Cookies.TryGetValue(RefreshCookieName, out var presentedToken))
        return InvalidRefresh();
    if (!tokenService.TryValidateRefreshToken(presentedToken, out var tokenUserId))
        return InvalidRefresh();

    var now = DateTime.UtcNow;
    var tokenHash = HashToken(presentedToken);
    await using var transaction = await context.Database.BeginTransactionAsync();
    var revoked = await context.RefreshTokens
        .Where(token => token.TokenHash == tokenHash
            && token.UserId == tokenUserId
            && token.RevokedAtUtc == null
            && token.ExpiresAtUtc > now)
        .ExecuteUpdateAsync(update => update.SetProperty(token => token.RevokedAtUtc, now));

    if (revoked != 1)
    {
        await transaction.RollbackAsync();
        return InvalidRefresh();
    }

    var user = await context.Users.FindAsync(tokenUserId);
    if (user is null)
    {
        await transaction.RollbackAsync();
        return InvalidRefresh();
    }

    var replacement = CreateRefreshToken(user);
    context.RefreshTokens.Add(replacement.Record);
    await context.RefreshTokens
        .Where(token => token.RevokedAtUtc != null || token.ExpiresAtUtc <= now)
        .ExecuteDeleteAsync();
    await context.SaveChangesAsync();
    await transaction.CommitAsync();

    WriteAuthCookies(tokenService.CreateAccessToken(user), replacement.PlainText);
    return Ok(new { user = ToUserResponse(user) });
}

[HttpPost("logout")]
[AllowAnonymous]
public async Task<IActionResult> Logout()
{
    if (Request.Cookies.TryGetValue(RefreshCookieName, out var presentedToken))
    {
        var tokenHash = HashToken(presentedToken);
        var now = DateTime.UtcNow;
        await context.RefreshTokens
            .Where(token => token.TokenHash == tokenHash && token.RevokedAtUtc == null)
            .ExecuteUpdateAsync(update => update.SetProperty(token => token.RevokedAtUtc, now));
    }

    ClearAuthCookies();
    return NoContent();
}

private async Task IssueSessionAsync(AppUser user)
{
    var now = DateTime.UtcNow;
    var refresh = CreateRefreshToken(user);
    context.RefreshTokens.Add(refresh.Record);
    await context.RefreshTokens
        .Where(token => token.RevokedAtUtc != null || token.ExpiresAtUtc <= now)
        .ExecuteDeleteAsync();
    await context.SaveChangesAsync();
    WriteAuthCookies(tokenService.CreateAccessToken(user), refresh.PlainText);
}

private IActionResult InvalidRefresh()
{
    ClearAuthCookies();
    return Unauthorized(new { error = "Сессия истекла. Войдите снова." });
}

private void WriteAuthCookies(string accessToken, string refreshToken)
{
    Response.Cookies.Append(AccessCookieName, accessToken, new CookieOptions
    {
        HttpOnly = true,
        Path = "/api",
        MaxAge = AccessLifetime,
        IsEssential = true
    });
    Response.Cookies.Append(RefreshCookieName, refreshToken, new CookieOptions
    {
        HttpOnly = true,
        Path = "/api/auth",
        MaxAge = RefreshLifetime,
        IsEssential = true
    });
}

private void ClearAuthCookies()
{
    Response.Cookies.Delete(AccessCookieName, new CookieOptions
    {
        HttpOnly = true,
        Path = "/api"
    });
    Response.Cookies.Delete(RefreshCookieName, new CookieOptions
    {
        HttpOnly = true,
        Path = "/api/auth"
    });
}

private (RefreshToken Record, string PlainText) CreateRefreshToken(AppUser user)
{
    var now = DateTime.UtcNow;
    var issued = tokenService.CreateRefreshToken(user);
    return (new RefreshToken
    {
        UserId = user.Id,
        TokenHash = HashToken(issued.Value),
        CreatedAtUtc = now,
        ExpiresAtUtc = issued.ExpiresAtUtc
    }, issued.Value);
}

private static string HashToken(string token) =>
    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

private static object ToUserResponse(AppUser user) =>
    new { user.Id, user.Email, user.Username, user.Role };
}
