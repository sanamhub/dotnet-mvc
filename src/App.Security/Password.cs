namespace App.Security;

/// <summary>
/// Password hashing with bcrypt. The enhanced variant pre-hashes with SHA-384, so input beyond
/// bcrypt's 72 byte limit still counts.
/// </summary>
public static class Password
{
    private const int WorkFactor = 12;

    public static string EnhancedHash(string nakedPassword) =>
        BCrypt.Net.BCrypt.EnhancedHashPassword(nakedPassword, WorkFactor);

    public static bool EnhancedVerify(string nakedPassword, string hashedPassword) =>
        BCrypt.Net.BCrypt.EnhancedVerify(nakedPassword, hashedPassword);
}
