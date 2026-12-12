using System.ComponentModel.DataAnnotations;

namespace ValeraApi.DTOs;

public class RegisterRequest
{
    [Required, MinLength(2), MaxLength(80)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record AuthResponse(string Token, string Role);

public record CurrentUserResponse(int Id, string Username, string Email, string Role);
