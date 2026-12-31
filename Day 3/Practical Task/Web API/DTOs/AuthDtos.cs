using System.ComponentModel.DataAnnotations;

namespace Day3Api.DTOs;

public record RegisterDto(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 12)] string Password);
public record LoginDto(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);
public record RefreshDto([Required, StringLength(256, MinimumLength = 20)] string RefreshToken);
public record TokenDto(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);
