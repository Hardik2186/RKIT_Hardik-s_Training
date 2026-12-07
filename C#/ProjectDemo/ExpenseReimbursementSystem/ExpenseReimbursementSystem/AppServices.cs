using ExpenseReimbursementSystem.Authentication;
using ExpenseReimbursementSystem.Database;
using ServiceStack.OrmLite;

namespace ExpenseReimbursementSystem
{
    /// <summary>
    /// Provides shared database factories and password hashing services for the application.
    /// </summary>
    public static class AppServices
    {
        public static DbConnectionFactory dbConnectionFactory { get; } = new DbConnectionFactory();

        public static OrmLiteConnectionFactory ormLiteDbFactory { get; } = new OrmLiteDbFactory().GetFactory();

        public static IPasswordHasher passwordHasher { get; } = new PasswordHasher();
    }
}