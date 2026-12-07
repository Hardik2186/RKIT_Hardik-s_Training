using ExpenseReimbursementSystem.Entities;
using MySql.Data.MySqlClient;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles adding a new employee to the system.
    /// </summary>
    internal class AddEmployee
    {
        /// <summary>
        /// Prompts for employee details, hashes the password, and inserts the employee into the database.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____ADD EMPLOYEE____");
            Console.WriteLine();

            Console.Write("User Name  : ");
            string userName = Console.ReadLine();

            Console.Write("Email      : ");
            string email = Console.ReadLine();

            Console.Write("Password   : ");
            string password = Console.ReadLine();

            Console.Write("Department : ");
            string department = Console.ReadLine();

            Console.Write("Manager Id : ");
            int managerInput = Convert.ToInt32(Console.ReadLine());

            Console.Write("Role Id    : ");
            int roleId = Convert.ToInt32(Console.ReadLine());

            int? managerId = managerInput == 0 ? null : managerInput;

            string passwordHash = AppServices.passwordHasher.Hash(password);

            string query = @"
                INSERT INTO Users
                (
                    userName,
                    email,
                    passwordHash,
                    department,
                    managerId,
                    roleId,
                    isActive,
                    createdDate
                )
                VALUES
                (
                    @userName,
                    @email,
                    @passwordHash,
                    @department,
                    @managerId,
                    @roleId,
                    @isActive,
                    @createdDate
                );

                SELECT LAST_INSERT_ID();";

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            using MySqlCommand command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@userName", userName);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@passwordHash", passwordHash);
            command.Parameters.AddWithValue("@department", department);
            command.Parameters.AddWithValue("@managerId",managerId.HasValue ? managerId.Value : DBNull.Value);
            command.Parameters.AddWithValue("@roleId", roleId);
            command.Parameters.AddWithValue("@isActive", true);
            command.Parameters.AddWithValue("@createdDate", DateTime.Now);

            connection.Open();

            int userId = Convert.ToInt32(command.ExecuteScalar());

            Console.WriteLine();
            Console.WriteLine("Inserted......");
            Console.WriteLine("User Id : " + userId);
        }
    }
}