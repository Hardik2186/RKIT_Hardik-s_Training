using ExpenseReimbursementSystem.Entities;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementSystem.Authentication
{
    /// <summary>
    /// Handles user authentication and returns the authenticated user.
    /// </summary>
    public class Login
    {
        /// <summary>
        /// Prompts the user for credentials, validates the account and password,
        /// and returns the authenticated user.
        /// </summary>
        /// <returns>
        /// The authenticated Users object if the login is successful; otherwise, null.
        /// </returns>
        public Users Run()
        {
            Console.WriteLine("EXPENSE REIMBURSEMENT SYSTEM");
            Console.WriteLine();

            Console.Write("UserId   : ");
            int userId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Password : ");
            string password = Console.ReadLine();

            Console.WriteLine();

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            string query = @"
                SELECT passwordHash, isActive
                FROM Users
                WHERE userId = @userId";

            using MySqlCommand command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@userId", userId);

            connection.Open();

            using MySqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                Console.WriteLine("Credentials are Invalid");
                return null;
            }

            bool isActive = Convert.ToBoolean(reader["isActive"]);

            if (!isActive)
            {
                Console.WriteLine("User account is inactive");
                return null;
            }

            string storedHash = reader["passwordHash"].ToString();

            if (!AppServices.passwordHasher.Verify(password, storedHash))
            {
                Console.WriteLine("Credentials are Invalid");
                return null;
            }

            reader.Close();

            using IDbConnection db = AppServices.ormLiteDbFactory.Open();

            Users user = db.SingleById<Users>(userId);

            Console.WriteLine("Welcome to ERS, " + user.userName);
            Console.WriteLine();

            return user;
        }
    }
}