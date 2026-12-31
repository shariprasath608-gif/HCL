using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Day3Api.DTOs;
using Day3Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Day3Api.Services;

public class JwtOptions
{
    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public int AccessMinutes { get; set; } = 15;
    public int RefreshDays { get; set; } = 7;
}

public class TokenService(JwtOptions options, UserManager<IdentityUser> users)
{
    public static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    public async Task<(TokenDto Response, RefreshToken Stored)> IssueAsync(IdentityUser user, Guid? familyId = null)
    {
        var now = DateTimeOffset.UtcNow;
        var expires = now.AddMinutes(options.AccessMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };
        claims.AddRange((await users.GetRolesAsync(user)).Select(r => new Claim("role", r)));
        var jwt = new JwtSecurityToken(options.Issuer, options.Audience, claims,
            now.UtcDateTime, expires.UtcDateTime,
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)), SecurityAlgorithms.HmacSha256));
        var access = new JwtSecurityTokenHandler().WriteToken(jwt);
        var plainRefresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var stored = new RefreshToken
        {
            TokenHash = Hash(plainRefresh), UserId = user.Id, FamilyId = familyId ?? Guid.NewGuid(),
            ExpiresAt = now.AddDays(options.RefreshDays)
        };
        return (new TokenDto(access, plainRefresh, expires), stored);
    }
}
