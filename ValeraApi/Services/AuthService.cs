using Microsoft.EntityFrameworkCore;
using ValeraApi.Data;
using ValeraApi.DTOs;
using ValeraApi.Models;

namespace ValeraApi.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwords;
    private readonly TokenService _tokens;

    public AuthService(
        AppDbContext context,
        PasswordService passwords,
        TokenService tokens)
    {
        _context = context;
        _passwords = passwords;
        _tokens = tokens;
    }

    public async Task<bool> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(user => user.Email == email))
        {
            return false;
        }

        var user = new User
        {
            Username = request.Username.Trim(),
            Email = email,
            Role = "User"
        };

        user.PasswordHash = _passwords.Hash(user, request.Password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _context.Users.SingleOrDefaultAsync(item => item.Email == email);

        if (user is null || !_passwords.Verify(user, request.Password))
        {
            return null;
        }

        return new AuthResponse(_tokens.CreateToken(user), user.Role);
    }
}
