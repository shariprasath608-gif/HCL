using Marketplace.Api;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

public class RegistrationServiceTests
{
    [Fact]
    public void Register_ValidRequest_ReturnsNewUserAndHashesPassword()
    {
        var repo = new Mock<IRegistrationRepository>();
        Registration? saved = null;
        repo.Setup(r => r.TryAdd(It.IsAny<Registration>()))
            .Callback<Registration>(r => saved = r).Returns(true);
        var hasher = new PasswordHasher<Registration>();
        var service = new RegistrationService(repo.Object, hasher, NullLogger<RegistrationService>.Instance);
        var request = new RegistrationRequest("Hari", "hari@example.test", "StrongPass123!");
        var result = service.Register(request);
        Assert.NotNull(result);
        Assert.NotNull(saved);
        Assert.Equal(saved.Id, result.Id);
        Assert.NotEqual(request.Password, saved.PasswordHash);
        Assert.NotEqual(PasswordVerificationResult.Failed,
            hasher.VerifyHashedPassword(saved, saved.PasswordHash, request.Password));
        repo.Verify(r => r.TryAdd(It.IsAny<Registration>()), Times.Once);
    }

    [Fact]
    public void Register_DuplicateEmail_ReturnsNull()
    {
        var repo = new Mock<IRegistrationRepository>();
        repo.Setup(r => r.TryAdd(It.IsAny<Registration>())).Returns(false);
        var service = new RegistrationService(repo.Object, new PasswordHasher<Registration>(),
            NullLogger<RegistrationService>.Instance);
        Assert.Null(service.Register(new("Hari", "hari@example.test", "StrongPass123!")));
    }
}
