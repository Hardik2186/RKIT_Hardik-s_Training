using ExpenseReimbursementSystem.Entities;
using ExpenseReimbursementSystem.Enums;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.MySql;
using System.Data;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles creating expense claims for events assigned to the current user.
    /// </summary>
    internal class CreateClaim
    {
        /// <summary>
        /// Displays the user's assigned events, collects expense details,
        /// and creates a new expense claim with Draft status.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____CREATE EXPENSE CLAIM____");
            Console.WriteLine();

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();

            connection.Open();

            /*string eventQuery = @"
                SELECT e.eventId, e.eventName, e.location
                FROM Events e
                INNER JOIN EventEmployees ee
                    ON e.eventId = ee.eventId
                WHERE ee.employeeId = @employeeId";

            using MySqlCommand eventCommand = new MySqlCommand(eventQuery, connection);

            eventCommand.Parameters.AddWithValue("@employeeId",CurrentUser.user.userId);

            using MySqlDataReader reader = eventCommand.ExecuteReader();*/

            using IDbConnection db = AppServices.ormLiteDbFactory.Open();

            SqlExpression<Events> joinQuery = db.From<Events>()
                .Join<Events, EventEmployees>((e, ee) => e.eventId == ee.eventId)
                .Where<EventEmployees>(ee => ee.employeeId == CurrentUser.user.userId);

            List<Events> events = db.Select<Events>(joinQuery);

            Console.WriteLine("Assigned Events");
            Console.WriteLine("----------------");

            //bool hasEvents = false;

            if (events.Count == 0)
            {
                Console.WriteLine("No events assigned to you.");
                return;
            }

            foreach (var event1 in events)
            {
                //hasEvents = true;
                Console.WriteLine($"{event1.eventId} - {event1.eventName} - {event1.location}");
            }
            /*while (reader.Read())
            {
                hasEvents = true;

                Console.WriteLine(
                    $"{reader["eventId"]} - " +
                    $"{reader["eventName"]} - " +
                    $"{reader["location"]}");
            }

            reader.Close();*/

            

            Console.WriteLine();
            Console.Write("Event Id    : ");
            int eventId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Category Id : ");
            int categoryId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Amount      : ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Expense Date: ");
            DateTime expenseDate = Convert.ToDateTime(Console.ReadLine());

            string query = @"
                INSERT INTO ExpenseClaims
                (
                    userId,
                    eventId,
                    categoryId,
                    amount,
                    expenseDate,
                    currentStatus,
                    createdDate
                )
                VALUES
                (
                    @userId,
                    @eventId,
                    @categoryId,
                    @amount,
                    @expenseDate,
                    @currentStatus,
                    @createdDate
                );

                SELECT LAST_INSERT_ID();";

            using MySqlCommand command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@userId", CurrentUser.user.userId);
            command.Parameters.AddWithValue("@eventId", eventId);
            command.Parameters.AddWithValue("@categoryId", categoryId);
            command.Parameters.AddWithValue("@amount", amount);
            command.Parameters.AddWithValue("@expenseDate", expenseDate);
            command.Parameters.AddWithValue("@currentStatus", ClaimStatus.Draft.ToString());
            command.Parameters.AddWithValue("@createdDate", DateTime.Now);

            int claimId = Convert.ToInt32(command.ExecuteScalar());

            Console.WriteLine();
            Console.WriteLine("Claim created successfully.");
            Console.WriteLine("Claim Id : " + claimId);
            Console.WriteLine("Status   : Draft");
        }
    }
}