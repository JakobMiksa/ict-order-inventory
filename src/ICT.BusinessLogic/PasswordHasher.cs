using System.Security.Cryptography;

namespace ICT.BusinessLogic;

public static class PasswordHasher
{
    private const int Iterations = 100000;

    public static byte[] Hash(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
    }

    public static bool IsCorrect(string password, byte[] salt, byte[] savedHash)
    {
        byte[] hash = Hash(password, salt);
        return CryptographicOperations.FixedTimeEquals(hash, savedHash);
    }
}
