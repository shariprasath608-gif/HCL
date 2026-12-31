using Day3Api.Data;
using Day3Api.DTOs;
using Day3Api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Day3Api.Services;

public class AuthService(ShopDbContext db, UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, TokenService tokens)
{
    public async Task RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var user = new IdentityUser { UserName = dto.Email.Trim(), Email = dto.Email.Trim() };
        Check(await users.CreateAsync(user, dto.Password));
        Check(await users.AddToRoleAsync(user, "User"));
        await tx.CommitAsync(ct);
    }

    public async Task<TokenDto> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(dto.Email.Trim());
        if (user is null) throw InvalidCredentials();
        var result = await signIn.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (!result.Succeeded) throw InvalidCredentials();
        var pair = await tokens.IssueAsync(user);
        db.RefreshTokens.Add(pair.Stored);
        await db.SaveChangesAsync(ct);
        return pair.Response;
    }

    public async Task<TokenDto> RefreshAsync(string token, CancellationToken ct)
    {
        var hash = TokenService.Hash(token);
        var stored = await db.RefreshTokens.Include(t => t.User).SingleOrDefaultAsync(t => t.TokenHash == hash, ct);
        var now = DateTimeOffset.UtcNow;
        if (stored is null) throw InvalidRefresh();
        if (stored.RevokedAt.HasValue)
        {
            await db.RefreshTokens.Where(t => t.FamilyId == stored.FamilyId && t.RevokedAt == null)
                .ExecuteUpdateAsync(t => t.SetProperty(x => x.RevokedAt, now), ct);
            throw InvalidRefresh();
        }
        if (stored.ExpiresAt <= now || await users.IsLockedOutAsync(stored.User)) throw InvalidRefresh();
        var pair = await tokens.IssueAsync(stored.User, stored.FamilyId);
        stored.RevokedAt = now;
        db.RefreshTokens.Add(pair.Stored);
        await db.SaveChangesAsync(ct);
        return pair.Response;
    }

    public async Task LogoutAsync(string token, CancellationToken ct)
    {
        var hash = TokenService.Hash(token);
        var stored = await db.RefreshTokens.AsNoTracking().SingleOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (stored is null) return;
        var now = DateTimeOffset.UtcNow;
        await db.RefreshTokens.Where(t => t.FamilyId == stored.FamilyId && t.RevokedAt == null)
            .ExecuteUpdateAsync(t => t.SetProperty(x => x.RevokedAt, now), ct);
    }

    private static ApiException InvalidCredentials() => new(401, "Invalid email or password.");
    private static ApiException InvalidRefresh() => new(401, "Invalid or expired refresh token.");
    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code.StartsWith("Duplicate", StringComparison.Ordinal)))
                throw new ApiException(409, "An account with this email already exists.");
            throw new ApiException(400, string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}
