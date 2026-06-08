using Microsoft.Data.Sqlite;

namespace SafeVault.Services;

public class UserService
{
    private readonly string _connectionString;

    public UserService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void CreateUsersTable()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        const string query = @"
            CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                Username VARCHAR(100) NOT NULL UNIQUE,
                Email VARCHAR(100) NOT NULL,
                PasswordHash VARCHAR(255) NOT NULL,
                Role VARCHAR(50) NOT NULL DEFAULT 'user'
            );";

        using var command = new SqliteCommand(query, connection);
        command.ExecuteNonQuery();
    }

    public void AddUser(string username, string email, string password, string role = "user")
    {
        var safeUsername = InputValidator.SanitizeInput(username);
        var safeEmail = InputValidator.SanitizeInput(email);
        var safeRole = InputValidator.SanitizeInput(role);

        if (!InputValidator.IsValidUsername(safeUsername))
        {
            throw new ArgumentException("Invalid username.", nameof(username));
        }

        if (!InputValidator.IsValidEmail(safeEmail))
        {
            throw new ArgumentException("Invalid email.", nameof(email));
        }

        if (safeRole != "admin" && safeRole != "user")
        {
            throw new ArgumentException("Invalid role.", nameof(role));
        }

        var passwordHash = PasswordHasher.HashPassword(password);

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        const string query = @"
            INSERT INTO Users (Username, Email, PasswordHash, Role)
            VALUES (@Username, @Email, @PasswordHash, @Role);";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Username", safeUsername);
        command.Parameters.AddWithValue("@Email", safeEmail);
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@Role", safeRole);

        command.ExecuteNonQuery();
    }

    public string? GetUserEmailByUsername(string username)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        const string query = "SELECT Email FROM Users WHERE Username = @Username;";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Username", username);

        var result = command.ExecuteScalar();
        return result?.ToString();
    }

    public string? GetUserRole(string username)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        const string query = "SELECT Role FROM Users WHERE Username = @Username;";

        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Username", username);

        var result = command.ExecuteScalar();
        return result?.ToString();
    }

    public string EncodeOutput(string? input)
    {
        return InputValidator.SanitizeInput(input);
    }
}
