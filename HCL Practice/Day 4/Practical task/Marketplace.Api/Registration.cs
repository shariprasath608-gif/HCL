using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Api;

public sealed record RegistrationRequest(
    [Required, StringLength(80, MinimumLength = 2)] string Name,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 12)] string Password);
public sealed record RegistrationResponse(Guid Id, string Name);
public sealed class Registration
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public required string Email { get; init; }
    public string PasswordHash { get; set; } = "";
}
public interface IRegistrationRepository
{
    bool TryAdd(Registration registration);
}
public sealed class RegistrationRepository : IRegistrationRepository
{
    private readonly ConcurrentDictionary<string, Registration> users =
        new(StringComparer.OrdinalIgnoreCase);
    public bool TryAdd(Registration registration) =>
        users.TryAdd(registration.Email, registration);
}
public sealed class RegistrationService(
    IRegistrationRepository repository,
    IPasswordHasher<Registration> passwordHasher,
    ILogger<RegistrationService> logger)
{
    public RegistrationResponse? Register(RegistrationRequest request)
    {
        var registration = new Registration
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim()
        };
        registration.PasswordHash = passwordHasher.HashPassword(registration, request.Password);
        if (!repository.TryAdd(registration))
        {
            logger.LogWarning("Registration rejected: duplicate account");
            return null;
        }
        logger.LogInformation("Registration created for user {UserId}", registration.Id);
        return new(registration.Id, registration.Name);
    }
}
[ApiController]
[Route("api/registrations")]
public sealed class RegistrationsController(RegistrationService service) : ControllerBase
{
    [HttpPost]
    public IActionResult Create(RegistrationRequest request)
    {
        if (request.Name.Trim().Length < 2)
        {
            ModelState.AddModelError(nameof(request.Name), "Enter at least two non-space characters.");
            return ValidationProblem(ModelState);
        }
        var result = service.Register(request);
        return result is null
            ? Conflict(new ProblemDetails { Status = 409, Title = "Account already exists" })
            : StatusCode(StatusCodes.Status201Created, result);
    }
}
