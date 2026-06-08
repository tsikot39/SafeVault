using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void SQLInjectionInput_ShouldBeRejectedAsUsername()
    {
        const string maliciousInput = "' OR '1'='1";

        var result = InputValidator.IsValidUsername(maliciousInput);

        Assert.That(result, Is.False);
    }

    [Test]
    public void DropTableInput_ShouldBeRejectedAsUsername()
    {
        const string maliciousInput = "admin'; DROP TABLE Users; --";

        var result = InputValidator.IsValidUsername(maliciousInput);

        Assert.That(result, Is.False);
    }

    [Test]
    public void XssInput_ShouldBeEncoded()
    {
        const string maliciousInput = "<script>alert('XSS')</script>";

        var sanitized = InputValidator.SanitizeInput(maliciousInput);

        Assert.That(sanitized, Does.Not.Contain("<script>"));
        Assert.That(sanitized, Does.Contain("&lt;script&gt;"));
    }

    [Test]
    public void ValidUsername_ShouldPass()
    {
        const string username = "john_user123";

        var result = InputValidator.IsValidUsername(username);

        Assert.That(result, Is.True);
    }

    [Test]
    public void InvalidEmail_ShouldFail()
    {
        const string email = "not-an-email";

        var result = InputValidator.IsValidEmail(email);

        Assert.That(result, Is.False);
    }

    [Test]
    public void ValidEmail_ShouldPass()
    {
        const string email = "test@example.com";

        var result = InputValidator.IsValidEmail(email);

        Assert.That(result, Is.True);
    }
}
