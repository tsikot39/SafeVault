using Microsoft.Data.Sqlite;

namespace SafeVault.Services;

public class AuthService
{
    private readonly string _connectionString;

    public AuthService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool AuthenticateUser(string username, string password)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        const string query = "SELECT PasswordHash FROM Users WHERE Username = @Username;";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Username", username);

        var result = command.ExecuteScalar();

        if (result is null)
        {
            return false;
        }

        return PasswordHasher.VerifyPassword(password, result.ToString()!);
    }
}
