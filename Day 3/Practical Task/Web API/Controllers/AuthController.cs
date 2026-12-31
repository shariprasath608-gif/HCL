using Day3Api.DTOs;
using Day3Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day3Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto, CancellationToken ct)
    {
        await service.RegisterAsync(dto, ct);
        return StatusCode(201, new { message = "Account registered with the User role." });
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto, CancellationToken ct)
        => Ok(await service.LoginAsync(dto, ct));

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenDto>> Refresh(RefreshDto dto, CancellationToken ct)
        => Ok(await service.RefreshAsync(dto.RefreshToken, ct));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshDto dto, CancellationToken ct)
    {
        await service.LogoutAsync(dto.RefreshToken, ct);
        return NoContent();
    }
}
