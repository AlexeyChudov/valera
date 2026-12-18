using Microsoft.AspNetCore.Http.HttpResults;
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

    public async Task<bool> RegisterAsync(RegisterRequest requestData)
    {
        string email = requestData.Email.Trim().ToLowerInvariant();
        User u = await _context.Users.SingleAsync(user => user.Email == requestData.Email);
        if (u != null)
        {
            return false;
        }
        User created = new User(requestData.Username, requestData.Email);
        string hash = _passwords.Hash(created, requestData.Password);
        created.PasswordHash = hash;
        _context.Users.Add(created);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        User? user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user is null)
        {
            return null;
        }
        _passwords.Verify(user, request.Password);
        string token = _tokens.CreateToken(user);
        var response = new AuthResponse(token, user.Role);
        return response;
    }
}
