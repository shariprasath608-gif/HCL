using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day3Api.Controllers;

[ApiController]
[Route("api/access")]
public class AccessController : ControllerBase
{
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult Admin() => Ok(new { message = "Admin access granted." });

    [HttpGet("user")]
    [Authorize(Roles = "User")]
    public IActionResult UserArea() => Ok(new { message = "User access granted." });
}
