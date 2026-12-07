namespace ExpenseReimbursementSystem.Authentication
{
    /// <summary>
    /// Defines methods for hashing passwords and verifying passwords against stored hashes.
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Hashes a plain-text password.
        /// </summary>
        /// <param name="password">The plain-text password to hash.</param>
        /// <returns>The hashed representation of the password.</returns>
        string Hash(string password);

        /// <summary>
        /// Verifies a plain-text password against a stored password hash.
        /// </summary>
        /// <param name="password">The plain-text password to verify.</param>
        /// <param name="storedHash">The stored hash to compare against.</param>
        /// <returns>true, if the password matches the stored hash; otherwise,it's false.</returns>
        bool Verify(string password, string storedHash);
    }
}