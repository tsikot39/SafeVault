using SafeVault.Services;

Console.WriteLine("SafeVault secure application demo");

var safeUsername = InputValidator.SanitizeInput("john_user123");
Console.WriteLine($"Sanitized username: {safeUsername}");
