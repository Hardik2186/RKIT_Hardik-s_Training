using ExpenseReimbursementSystem.Entities;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles creating events and assigning active employees to them.
    /// </summary>
    internal class AddEvent
    {
        /// <summary>
        /// Prompts for event details, displays active employees, assigns selected employees,
        /// and creates the event and employee assignments within a transaction.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____ADD EVENT____");
            Console.WriteLine();

            Console.Write("Event Name : ");
            string eventName = Console.ReadLine();

            Console.Write("Location   : ");
            string location = Console.ReadLine();

            Console.Write("Start Date : ");
            DateTime startDate = Convert.ToDateTime(Console.ReadLine());

            Console.Write("End Date   : ");
            DateTime endDate = Convert.ToDateTime(Console.ReadLine());

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            connection.Open();

            /*string employeeQuery = @"
                SELECT userId, userName
                FROM Users
                WHERE isActive = 1";

            using MySqlCommand employeeCommand =
                new MySqlCommand(employeeQuery, connection);

            using MySqlDataReader reader = employeeCommand.ExecuteReader();*/
            using IDbConnection db = AppServices.ormLiteDbFactory.Open();
            List<Users> users = db.Select<Users>(e => e.isActive);

            Console.WriteLine();
            Console.WriteLine("Available Employees");
            Console.WriteLine("-------------------");

            foreach(Users user in users)
            {
                Console.WriteLine($"{user.userId} - {user.userName}");
            }
            /*while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["userId"]} - {reader["userName"]}");
            }

            reader.Close();
*/
            Console.WriteLine();
            Console.Write("Enter Employee IDs (comma separated) : ");

            string input = Console.ReadLine();

            List<int> employeeIds = input
                .Split(',')
                .Select(id => Convert.ToInt32(id.Trim()))
                .ToList();

            MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string eventQuery = @"
                    INSERT INTO Events
                    (
                        createdByUserId,
                        eventName,
                        location,
                        startDate,
                        endDate
                    )
                    VALUES
                    (
                        @createdByUserId,
                        @eventName,
                        @location,
                        @startDate,
                        @endDate
                    );

                    SELECT LAST_INSERT_ID();";

                using MySqlCommand eventCommand = new MySqlCommand(eventQuery, connection, transaction);

                eventCommand.Parameters.AddWithValue("@createdByUserId", CurrentUser.user.userId);

                eventCommand.Parameters.AddWithValue("@eventName", eventName);

                eventCommand.Parameters.AddWithValue("@location", location);

                eventCommand.Parameters.AddWithValue("@startDate", startDate);

                eventCommand.Parameters.AddWithValue("@endDate", endDate);

                int eventId = Convert.ToInt32(eventCommand.ExecuteScalar());

                foreach (int employeeId in employeeIds)
                {
                    string employeeEventQuery = @"
                        INSERT INTO EventEmployees
                        (
                            eventId,
                            employeeId
                        )
                        VALUES
                        (
                            @eventId,
                            @employeeId
                        )";

                    using MySqlCommand employeeEventCommand = new MySqlCommand(employeeEventQuery,connection,transaction);

                    employeeEventCommand.Parameters.AddWithValue("@eventId", eventId);

                    employeeEventCommand.Parameters.AddWithValue("@employeeId", employeeId);

                    employeeEventCommand.ExecuteNonQuery();
                }

                transaction.Commit();

                Console.WriteLine();
                Console.WriteLine("Event created successfully.");
                Console.WriteLine("Event Id : " + eventId);
            }
            catch
            {
                transaction.Rollback();

                Console.WriteLine();
                Console.WriteLine("Event creation failed.");
            }
        }
    }
}