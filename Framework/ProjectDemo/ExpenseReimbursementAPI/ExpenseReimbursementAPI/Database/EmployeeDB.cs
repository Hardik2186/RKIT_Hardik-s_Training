using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using System;

namespace ExpenseReimbursementAPI.Database
{
    public static class EmployeeDB
    {
        /// <summary>
        /// Checks whether an email address already exists in the database.
        /// </summary>
        /// <param name="email">Email address to check.</param>
        /// <returns>True if the email exists; otherwise, false.</returns>
        public static bool EmailExists(string email)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE email = @email";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@email", email);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Checks whether an active user exists with the specified user ID.
        /// </summary>
        /// <param name="userId">ID of the user to check.</param>
        /// <returns>True if an active user exists; otherwise, false.</returns>
        public static bool UserExists(int userId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE userId = @userId
                    AND isActive = 1";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Adds a new employee to the Users table.
        /// </summary>
        /// <param name="employee">Employee details to be added.</param>
        /// <returns>The ID of the newly created employee.</returns>
        public static int AddEmployee(Users employee)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();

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

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userName", employee.userName);
                    command.Parameters.AddWithValue("@email", employee.email);
                    command.Parameters.AddWithValue("@passwordHash", employee.passwordHash);
                    command.Parameters.AddWithValue("@department", employee.department);
                    command.Parameters.AddWithValue(
                        "@managerId",
                        (object)employee.managerId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@roleId", employee.roleId);
                    command.Parameters.AddWithValue("@isActive", employee.isActive);
                    command.Parameters.AddWithValue("@createdDate", employee.createdDate);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}