using ExpenseReimbursementSystem.Entities;
using ExpenseReimbursementSystem.Enums;
using MySql.Data.MySqlClient;
using ServiceStack.OrmLite;
using System.Data;

namespace ExpenseReimbursementSystem.Components
{
    /// <summary>
    /// Handles displaying and processing expense claims pending HR approval.
    /// </summary>
    internal class PendingClaims
    {
        /// <summary>
        /// Retrieves pending HR claims, validates the approver's permissions,
        /// and approves or rejects the selected claim while recording the approval history.
        /// </summary>
        public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("____PENDING CLAIMS____");
            Console.WriteLine();

            using MySqlConnection connection = AppServices.dbConnectionFactory.CreateConnection();
            connection.Open();

            /*string query = @"
                SELECT
                    c.claimId,
                    c.userId,
                    u.userName,
                    u.roleId,
                    u.managerId,
                    c.eventId,
                    c.categoryId,
                    c.amount,
                    c.expenseDate
                FROM ExpenseClaims c
                INNER JOIN Users u
                    ON c.userId = u.userId
                WHERE c.currentStatus = 'PendingHR'
                AND c.userId <> @currentUserId";

            using MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@currentUserId", CurrentUser.user.userId);

            using MySqlDataReader reader = command.ExecuteReader();*/
            using IDbConnection db = AppServices.ormLiteDbFactory.Open();

            SqlExpression<ExpenseClaims> sqlQuery = db.From<ExpenseClaims>()
                .Join<ExpenseClaims,Users>((e,u) => e.userId == u.userId)
                .Where<ExpenseClaims>(e=>e.currentStatus==ClaimStatus.PendingHR)
                .And(e=>e.userId != CurrentUser.user.userId);

            List<ExpenseClaims> pendingClaims = db.Select(sqlQuery);
            //bool hasClaims = false;

            Console.WriteLine("Claim Id | User | Event | Category | Amount | Date");
            Console.WriteLine("---------------------------------------------------");

            if (pendingClaims.Count==0)
            {
                Console.WriteLine("No pending claims.");
                return;
            }

            foreach (var pendingClaim in pendingClaims)
            {
                //hasClaims = true;
                Console.WriteLine($"{pendingClaim.claimId} | {pendingClaim.userId} | {pendingClaim.eventId} | {pendingClaim.categoryId} | {pendingClaim.amount} | {pendingClaim.createdDate}");
            }
            /*while (reader.Read())
            {
                hasClaims = true;

                Console.WriteLine(
                    $"{reader["claimId"]} | " +
                    $"{reader["userName"]} | " +
                    $"{reader["eventId"]} | " +
                    $"{reader["categoryId"]} | " +
                    $"{reader["amount"]} | " +
                    $"{Convert.ToDateTime(reader["expenseDate"]):dd-MM-yyyy}");
            }

            reader.Close();*/

            Console.WriteLine();
            Console.Write("Claim Id : ");
            int claimId = Convert.ToInt32(Console.ReadLine());

            string ownerQuery = @"
                SELECT
                    c.userId,
                    c.eventId,
                    u.roleId,
                    u.managerId
                FROM ExpenseClaims c
                INNER JOIN Users u
                    ON c.userId = u.userId
                WHERE c.claimId = @claimId
                AND c.currentStatus = 'PendingHR'";

            using MySqlCommand ownerCommand = new MySqlCommand(ownerQuery, connection);
            ownerCommand.Parameters.AddWithValue("@claimId", claimId);

            using MySqlDataReader ownerReader = ownerCommand.ExecuteReader();

            if (!ownerReader.Read())
            {
                Console.WriteLine("Claim not found or already processed.");
                return;
            }

            int ownerUserId = Convert.ToInt32(ownerReader["userId"]);
            int ownerRoleId = Convert.ToInt32(ownerReader["roleId"]);

            int? ownerManagerId = ownerReader["managerId"] == DBNull.Value
                ? null
                : Convert.ToInt32(ownerReader["managerId"]);

            ownerReader.Close();

            if (ownerUserId == CurrentUser.user.userId)
            {
                Console.WriteLine("You cannot approve your own claim.");
                return;
            }

            if (ownerRoleId == 2 && CurrentUser.user.managerId != null)
            {
                Console.WriteLine("Only Head HR can approve an HR employee claim.");
                return;
            }

            Console.WriteLine();
            Console.Write("Approve or Reject (A/R) : ");
            string choice = Console.ReadLine().ToUpper();

            if (choice != "A" && choice != "R")
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Console.Write("Remarks : ");
            string remarks = Console.ReadLine();

            string newClaimStatus = choice == "A"
                ? ClaimStatus.PendingAccounts.ToString()
                : ClaimStatus.Rejected.ToString();

            string approvalStatus = choice == "A"
                ? ApprovalStatus.Approved.ToString()
                : ApprovalStatus.Rejected.ToString();

            MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string updateQuery = @"
                    UPDATE ExpenseClaims
                    SET currentStatus = @currentStatus
                    WHERE claimId = @claimId
                    AND currentStatus = 'PendingHR'";

                using MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection, transaction);

                updateCommand.Parameters.AddWithValue("@currentStatus", newClaimStatus);
                updateCommand.Parameters.AddWithValue("@claimId", claimId);

                int rowsAffected = updateCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    transaction.Rollback();
                    Console.WriteLine("Claim was already processed.");
                    return;
                }

                string approvalQuery = @"
                    INSERT INTO ApprovalHistory
                    (
                        claimId,
                        approverId,
                        approvalLevel,
                        approvalStatus,
                        remarks,
                        approvedDate
                    )
                    VALUES
                    (
                        @claimId,
                        @approverId,
                        @approvalLevel,
                        @approvalStatus,
                        @remarks,
                        @approvedDate
                    )";

                using MySqlCommand approvalCommand =
                    new MySqlCommand(approvalQuery, connection, transaction);

                approvalCommand.Parameters.AddWithValue("@claimId", claimId);
                approvalCommand.Parameters.AddWithValue("@approverId", CurrentUser.user.userId);
                approvalCommand.Parameters.AddWithValue("@approvalLevel", ApprovalLevel.HR.ToString());
                approvalCommand.Parameters.AddWithValue("@approvalStatus", approvalStatus);
                approvalCommand.Parameters.AddWithValue("@remarks", remarks);
                approvalCommand.Parameters.AddWithValue("@approvedDate", DateTime.Now);

                approvalCommand.ExecuteNonQuery();

                transaction.Commit();

                Console.WriteLine();

                if (choice == "A")
                    Console.WriteLine("Claim approved and sent to Accounts.");
                else
                    Console.WriteLine("Claim rejected.");
            }
            catch
            {
                transaction.Rollback();
                Console.WriteLine("Unable to process claim.");
            }
        }
    }
}