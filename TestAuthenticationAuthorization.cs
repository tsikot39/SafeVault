using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class TestAuthenticationAuthorization
{
    [Test]
    public void PasswordHash_ShouldVerifyCorrectPassword()
    {
        const string password = "SecurePassword123!";
        var hash = PasswordHasher.HashPassword(password);

        var result = PasswordHasher.VerifyPassword(password, hash);

        Assert.That(result, Is.True);
    }

    [Test]
    public void PasswordHash_ShouldRejectIncorrectPassword()
    {
        const string password = "SecurePassword123!";
        const string wrongPassword = "WrongPassword123!";
        var hash = PasswordHasher.HashPassword(password);

        var result = PasswordHasher.VerifyPassword(wrongPassword, hash);

        Assert.That(result, Is.False);
    }

    [Test]
    public void AdminRole_ShouldAccessAdminDashboard()
    {
        var authorizationService = new AuthorizationService();

        var result = authorizationService.CanAccessAdminDashboard("admin");

        Assert.That(result, Is.True);
    }

    [Test]
    public void UserRole_ShouldNotAccessAdminDashboard()
    {
        var authorizationService = new AuthorizationService();

        var result = authorizationService.CanAccessAdminDashboard("user");

        Assert.That(result, Is.False);
    }

    [Test]
    public void EmptyRole_ShouldNotAccessAdminDashboard()
    {
        var authorizationService = new AuthorizationService();

        var result = authorizationService.CanAccessAdminDashboard("");

        Assert.That(result, Is.False);
    }
}
