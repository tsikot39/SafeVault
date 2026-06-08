using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class TestSecurityFixes
{
    [Test]
    public void EncodedOutput_ShouldPreventXssExecution()
    {
        var service = new UserService("Data Source=:memory:");
        const string maliciousInput = "<img src=x onerror=alert('xss')>";

        var encoded = service.EncodeOutput(maliciousInput);

        Assert.That(encoded, Does.Not.Contain("<img"));
        Assert.That(encoded, Does.Contain("&lt;img"));
    }

    [Test]
    public void ParameterizedQuery_ShouldTreatSqlInjectionAsData()
    {
        var databaseName = $"file:memdb_{Guid.NewGuid()}?mode=memory&cache=shared";
        var connectionString = $"Data Source={databaseName}";

        using var keepAliveConnection = new Microsoft.Data.Sqlite.SqliteConnection(connectionString);
        keepAliveConnection.Open();

        var userService = new UserService(connectionString);
        userService.CreateUsersTable();
        userService.AddUser("admin", "admin@example.com", "AdminPassword123!", "admin");

        var result = userService.GetUserEmailByUsername("' OR '1'='1");

        Assert.That(result, Is.Null);
    }
}
