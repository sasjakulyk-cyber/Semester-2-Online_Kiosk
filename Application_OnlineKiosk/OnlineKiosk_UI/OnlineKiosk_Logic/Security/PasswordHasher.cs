namespace OnlineKiosk_Logic.Security
{
    public static class PasswordHasher
    {
        private const int WorkFactor = 12;

        public static string Hash(string password)
        {
            ArgumentNullException.ThrowIfNull(password);
            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }

        public static bool Verify(string password, string storedHash)
        {
            ArgumentNullException.ThrowIfNull(password);
            return !string.IsNullOrWhiteSpace(storedHash)
                && BCrypt.Net.BCrypt.Verify(password, storedHash);
        }
    }
}
