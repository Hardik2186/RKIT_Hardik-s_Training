using MySql.Data.MySqlClient;

namespace ExpenseReimbursementSystem.Menus
{
    internal class AdminMenu
    {
        /// <summary>
        /// Displays the admin menu and handles administrator actions.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("____ADMIN MENU____");
                Console.WriteLine();
                Console.WriteLine("1. View All Users");
                Console.WriteLine("2. View All Claims");
                Console.WriteLine("3. View All Events");
                Console.WriteLine("4. View All Reimbursements");
                Console.WriteLine("5. Logout");
                Console.WriteLine();

                Console.Write("Enter Choice : ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        ViewUsers();
                        break;

                    case 2:
                        ViewClaims();
                        break;

                    case 3:
                        ViewEvents();
                        break;

                    case 4:
                        ViewReimbursements();
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        /// <summary>
        /// Retrieves and displays all users in the system.
        /// </summary>
        private void ViewUsers()
        {
            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            string query = @"
                SELECT userId, userName, email, department, roleId, managerId, isActive
                FROM Users
                ORDER BY userId";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine();
            Console.WriteLine("ID | Name | Email | Department | Role | Manager | Active");
            Console.WriteLine("----------------------------------------------------------");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["userId"]} | " +
                    $"{reader["userName"]} | " +
                    $"{reader["email"]} | " +
                    $"{reader["department"]} | " +
                    $"{reader["roleId"]} | " +
                    $"{reader["managerId"]} | " +
                    $"{reader["isActive"]}");
            }
        }

        /// <summary>
        /// Retrieves and displays all expense claims with their associated users.
        /// </summary>
        private void ViewClaims()
        {
            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            string query = @"
                SELECT
                    c.claimId,
                    u.userName,
                    c.eventId,
                    c.categoryId,
                    c.amount,
                    c.expenseDate,
                    c.currentStatus
                FROM ExpenseClaims c
                INNER JOIN Users u
                    ON c.userId = u.userId
                ORDER BY c.claimId DESC";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine();
            Console.WriteLine("Claim | User | Event | Category | Amount | Date | Status");
            Console.WriteLine("---------------------------------------------------------");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["claimId"]} | " +
                    $"{reader["userName"]} | " +
                    $"{reader["eventId"]} | " +
                    $"{reader["categoryId"]} | " +
                    $"{reader["amount"]} | " +
                    $"{Convert.ToDateTime(reader["expenseDate"]):dd-MM-yyyy} | " +
                    $"{reader["currentStatus"]}");
            }
        }

        /// <summary>
        /// Retrieves and displays all events in the system.
        /// </summary>
        private void ViewEvents()
        {
            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            string query = @"
                SELECT
                    eventId,
                    eventName,
                    location,
                    startDate,
                    endDate,
                    createdByUserId
                FROM Events
                ORDER BY eventId DESC";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine();
            Console.WriteLine("ID | Event | Location | Start | End | Created By");
            Console.WriteLine("-------------------------------------------------");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["eventId"]} | " +
                    $"{reader["eventName"]} | " +
                    $"{reader["location"]} | " +
                    $"{Convert.ToDateTime(reader["startDate"]):dd-MM-yyyy} | " +
                    $"{Convert.ToDateTime(reader["endDate"]):dd-MM-yyyy} | " +
                    $"{reader["createdByUserId"]}");
            }
        }

        /// <summary>
        /// Retrieves and displays all reimbursements with their associated claims and users.
        /// </summary>
        private void ViewReimbursements()
        {
            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            string query = @"
                SELECT
                    r.reimbursementId,
                    r.claimId,
                    c.userId,
                    u.userName,
                    c.amount,
                    r.paymentDate,
                    r.paymentReference,
                    r.currentStatus
                FROM Reimbursement r
                INNER JOIN ExpenseClaims c
                    ON r.claimId = c.claimId
                INNER JOIN Users u
                    ON c.userId = u.userId
                ORDER BY r.reimbursementId DESC";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine();
            Console.WriteLine("ID | Claim | User | Amount | Payment Date | Reference | Status");
            Console.WriteLine("--------------------------------------------------------------");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["reimbursementId"]} | " +
                    $"{reader["claimId"]} | " +
                    $"{reader["userName"]} | " +
                    $"{reader["amount"]} | " +
                    $"{Convert.ToDateTime(reader["paymentDate"])} | " +
                    $"{reader["paymentReference"]} | " +
                    $"{reader["currentStatus"]}");
            }
        }
    }
}