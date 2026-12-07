using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Database
{
    public static class ClaimDB
    {
        /// <summary>
        /// Checks whether an employee is assigned to the specified event.
        /// </summary>
        /// <param name="userId">The employee user ID.</param>
        /// <param name="eventId">The event ID.</param>
        /// <returns>True if the employee is assigned to the event; otherwise, false.</returns>
        public static bool IsEmployeeAssignedToEvent(int userId, int eventId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM EventEmployees
                    WHERE eventId = @eventId
                      AND employeeId = @userId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@eventId", eventId);
                    command.Parameters.AddWithValue("@userId", userId);

                    return Convert.ToInt32(
                        command.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Adds a new expense claim to the database.
        /// </summary>
        /// <param name="claim">The expense claim to add.</param>
        /// <returns>The ID of the newly created claim.</returns>
        public static int AddClaim(ExpenseClaims claim)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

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

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", claim.userId);
                    command.Parameters.AddWithValue("@eventId", claim.eventId);
                    command.Parameters.AddWithValue("@categoryId", claim.categoryId);
                    command.Parameters.AddWithValue("@amount", claim.amount);
                    command.Parameters.AddWithValue("@expenseDate", claim.expenseDate);
                    command.Parameters.AddWithValue("@currentStatus", claim.currentStatus.ToString());
                    command.Parameters.AddWithValue("@createdDate", claim.createdDate);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Retrieves all expense claims submitted by the specified user.
        /// </summary>
        /// <param name="userId">The user ID whose claims are retrieved.</param>
        /// <returns>A list of the user's expense claims.</returns>
        public static List<ClaimResponse> GetMyClaims(int userId)
        {
            List<ClaimResponse> claims = new List<ClaimResponse>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"SELECT claimId,
                               eventId,
                               categoryId,
                               amount,
                               expenseDate,
                               currentStatus,
                               createdDate
                        FROM ExpenseClaims
                        WHERE userId = @userId
                        ORDER BY claimId DESC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            claims.Add(new ClaimResponse
                            {
                                userId = userId,
                                claimId = reader.GetInt32("claimId"),
                                eventId = reader.GetInt32("eventId"),
                                categoryId = reader.GetInt32("categoryId"),
                                amount = reader.GetDecimal("amount"),
                                expenseDate = reader.GetDateTime("expenseDate"),
                                currentStatus = (ClaimStatus)Enum.Parse(
                                    typeof(ClaimStatus),
                                    reader.GetString("currentStatus")
                                ),
                                createdDate = reader.GetDateTime("createdDate")
                            });
                        }
                    }
                }
            }

            return claims;
        }

        /// <summary>
        /// Retrieves a specific expense claim belonging to the specified user.
        /// </summary>
        /// <param name="claimId">The ID of the claim.</param>
        /// <param name="userId">The ID of the claim owner.</param>
        /// <returns>The expense claim if found; otherwise, null.</returns>
        public static ExpenseClaims GetClaimById(int claimId, int userId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT claimId, userId, eventId, categoryId,
                           amount, expenseDate, currentStatus, createdDate
                    FROM ExpenseClaims
                    WHERE claimId = @claimId
                      AND userId = @userId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@claimId", claimId);
                    command.Parameters.AddWithValue("@userId", userId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new ExpenseClaims
                        {
                            claimId = reader.GetInt32("claimId"),
                            userId = reader.GetInt32("userId"),
                            eventId = reader.GetInt32("eventId"),
                            categoryId = reader.GetInt32("categoryId"),
                            amount = reader.GetDecimal("amount"),
                            expenseDate = reader.GetDateTime("expenseDate"),
                            currentStatus = (ClaimStatus)Enum.Parse(
                                    typeof(ClaimStatus),
                                    reader.GetString("currentStatus")
                                ),
                            createdDate = reader.GetDateTime("createdDate")
                        };
                    }
                }
            }
        }

        /// <summary>
        /// Changes an expense claim status to Pending HR.
        /// </summary>
        /// <param name="claimId">The ID of the claim to submit.</param>
        /// <returns>True if the claim was successfully submitted; otherwise, false.</returns>
        public static bool SubmitClaim(int claimId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                        UPDATE ExpenseClaims
                        SET currentStatus = @currentStatus
                        WHERE claimId = @claimId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@currentStatus", ClaimStatus.PendingHR.ToString());

                    command.Parameters.AddWithValue("@claimId", claimId);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Retrieves all expense claims that are pending HR approval.
        /// </summary>
        /// <returns>A list of claims pending HR approval.</returns>
        public static List<ClaimResponse> GetPendingHRClaims()
        {
            List<ClaimResponse> claims = new List<ClaimResponse>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                        SELECT claimId,
                               userId,
                               eventId,
                               categoryId,
                               amount,
                               expenseDate,
                               currentStatus,
                               createdDate
                        FROM ExpenseClaims
                        WHERE currentStatus = @currentStatus
                        ORDER BY claimId DESC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@currentStatus",ClaimStatus.PendingHR.ToString());

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            claims.Add(new ClaimResponse
                            {
                                userId = reader.GetInt32("userId"),
                                claimId = reader.GetInt32("claimId"),
                                eventId = reader.GetInt32("eventId"),
                                categoryId = reader.GetInt32("categoryId"),
                                amount = reader.GetDecimal("amount"),
                                expenseDate = reader.GetDateTime("expenseDate"),
                                currentStatus = (ClaimStatus)Enum.Parse(
                                    typeof(ClaimStatus),
                                    reader.GetString("currentStatus")
                                ),
                                createdDate = reader.GetDateTime("createdDate")
                            });
                        }
                    }
                }
            }

            return claims;
        }

        /// <summary>
        /// Retrieves the user who owns the specified expense claim.
        /// </summary>
        /// <param name="claimId">The ID of the claim.</param>
        /// <returns>The claim owner's user details if found; otherwise, null.</returns>
        public static Users GetClaimOwner(int claimId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                        SELECT u.*
                        FROM Users u
                        INNER JOIN ExpenseClaims c
                            ON c.userId = u.userId
                        WHERE c.claimId = @claimId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@claimId", claimId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return new Users
                        {
                            userId = Convert.ToInt32(reader["userId"]),
                            userName = reader["userName"].ToString(),
                            email = reader["email"].ToString(),
                            department = reader["department"].ToString(),
                            managerId = reader["managerId"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["managerId"]),
                            roleId = Convert.ToInt32(reader["roleId"]),
                            isActive = Convert.ToBoolean(reader["isActive"]),
                            createdDate = Convert.ToDateTime(reader["createdDate"])
                        };
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves a user by user ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>The user details if found; otherwise, null.</returns>
        public static Users GetUser(int userId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                        SELECT *
                        FROM Users
                        WHERE userId = @userId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return new Users
                        {
                            userId = Convert.ToInt32(reader["userId"]),
                            userName = reader["userName"].ToString(),
                            email = reader["email"].ToString(),
                            department = reader["department"].ToString(),
                            managerId = reader["managerId"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["managerId"]),
                            roleId = Convert.ToInt32(reader["roleId"]),
                            isActive = Convert.ToBoolean(reader["isActive"]),
                            createdDate = Convert.ToDateTime(reader["createdDate"])
                        };
                    }
                }
            }
        }

        /// <summary>
        /// Adds an approval history record for a claim.
        /// </summary>
        /// <param name="claimId">ID of the claim.</param>
        /// <param name="approverId">ID of the user approving or rejecting the claim.</param>
        /// <param name="approvalLevel">Approval level such as HR or Accounts.</param>
        /// <param name="approvalStatus">Approval result such as Approved or Rejected.</param>
        /// <param name="remarks">Remarks provided by the approver.</param>
        /// <param name="connection">Active MySQL database connection.</param>
        /// <param name="transaction">Current database transaction.</param>
        public static void AddApprovalHistory(
                int claimId,
                int approverId,
                ApprovalLevel approvalLevel,
                ApprovalStatus approvalStatus,
                string remarks,
                MySqlConnection connection,
                MySqlTransaction transaction)
        {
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

            using (MySqlCommand command = new MySqlCommand(approvalQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@claimId", claimId);
                command.Parameters.AddWithValue("@approverId", approverId);
                command.Parameters.AddWithValue("@approvalLevel", approvalLevel.ToString());
                command.Parameters.AddWithValue("@approvalStatus", approvalStatus.ToString());
                command.Parameters.AddWithValue("@remarks", (object)remarks ?? DBNull.Value);
                command.Parameters.AddWithValue("@approvedDate", DateTime.Now);

                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Approves or rejects an expense claim at the HR level and records the approval history.
        /// </summary>
        /// <param name="claimId">The ID of the claim.</param>
        /// <param name="approverId">The ID of the HR user approving or rejecting the claim.</param>
        /// <param name="approve">True to approve the claim; false to reject it.</param>
        /// <param name="remarks">Remarks provided by the approver.</param>
        /// <returns>True if the approval or rejection was successfully completed; otherwise, false.</returns>
        public static bool HRApproval(int claimId,int approverId,bool approve,string remarks)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string updateClaimQuery = @"
                            UPDATE ExpenseClaims
                            SET currentStatus = @currentStatus
                            WHERE claimId = @claimId
                              AND currentStatus = @pendingHR";

                        using (MySqlCommand command = new MySqlCommand(updateClaimQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@currentStatus",
                                approve
                                    ? ClaimStatus.PendingAccounts.ToString()
                                    : ClaimStatus.Rejected.ToString());

                            command.Parameters.AddWithValue("@claimId", claimId);
                            command.Parameters.AddWithValue(
                                "@pendingHR", ClaimStatus.PendingHR.ToString());

                            if (command.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        AddApprovalHistory(
                        claimId,
                        approverId,
                        ApprovalLevel.HR,
                        approve ? ApprovalStatus.Approved : ApprovalStatus.Rejected,
                        remarks,
                        connection,
                        transaction);

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves all expense claims that are pending Accounts approval.
        /// </summary>
        /// <returns>A list of claims pending Accounts approval.</returns>
        public static List<ClaimResponse> GetPendingAccountsClaims()
        {
            List<ClaimResponse> claims = new List<ClaimResponse>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT claimId,
                           userId,
                           eventId,
                           categoryId,
                           amount,
                           expenseDate,
                           currentStatus,
                           createdDate
                    FROM ExpenseClaims
                    WHERE currentStatus = @currentStatus
                    ORDER BY claimId DESC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@currentStatus",
                        ClaimStatus.PendingAccounts.ToString());

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            claims.Add(new ClaimResponse
                            {
                                claimId = reader.GetInt32("claimId"),
                                userId = reader.GetInt32("userId"),
                                eventId = reader.GetInt32("eventId"),
                                categoryId = reader.GetInt32("categoryId"),
                                amount = reader.GetDecimal("amount"),
                                expenseDate = reader.GetDateTime("expenseDate"),
                                currentStatus = (ClaimStatus)Enum.Parse(
                                    typeof(ClaimStatus),
                                    reader.GetString("currentStatus")
                                ),
                                createdDate = reader.GetDateTime("createdDate")
                            });
                        }
                    }
                }
            }

            return claims;
        }

        /// <summary>
        /// Approves or rejects an expense claim at the Accounts level.
        /// If approved, a reimbursement record is created.
        /// </summary>
        /// <param name="claimId">The ID of the claim.</param>
        /// <param name="approverId">The ID of the Accounts user.</param>
        /// <param name="approve">True to approve the claim; false to reject it.</param>
        /// <param name="remarks">Remarks provided by the approver.</param>
        /// <returns>True if the operation was successfully completed; otherwise, false.</returns>
        public static bool AccountsApproval(int claimId, int approverId, bool approve, string remarks)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        if (approve)
                        {
                            string reimbursementQuery = @"
                                    INSERT INTO Reimbursement
                                    (
                                        claimId,
                                        paymentDate,
                                        paymentReference,
                                        currentStatus
                                    )
                                    SELECT
                                        claimId,
                                        NULL,
                                        NULL,
                                        @currentStatus
                                    FROM ExpenseClaims
                                    WHERE claimId = @claimId
                                      AND currentStatus = @pendingAccounts";

                            using (MySqlCommand command = new MySqlCommand(reimbursementQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@claimId", claimId);
                                command.Parameters.AddWithValue(
                                    "@currentStatus",
                                    ReimbursementStatus.Pending.ToString());
                                command.Parameters.AddWithValue(
                                    "@pendingAccounts",
                                    ClaimStatus.PendingAccounts.ToString());

                                if (command.ExecuteNonQuery() == 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }
                        }
                        else
                        {
                            string updateClaimQuery = @"
                                    UPDATE ExpenseClaims
                                    SET currentStatus = @currentStatus
                                    WHERE claimId = @claimId
                                      AND currentStatus = @pendingAccounts";

                            using (MySqlCommand command = new MySqlCommand(updateClaimQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@currentStatus",ClaimStatus.Rejected.ToString());

                                command.Parameters.AddWithValue("@claimId", claimId);
                                command.Parameters.AddWithValue(
                                    "@pendingAccounts",
                                    ClaimStatus.PendingAccounts.ToString());

                                if (command.ExecuteNonQuery() == 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }
                        }
                        AddApprovalHistory(
                        claimId,
                        approverId,
                        ApprovalLevel.Accounts,
                        approve ? ApprovalStatus.Approved : ApprovalStatus.Rejected,
                        remarks,
                        connection,
                        transaction);

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves an expense claim by its ID.
        /// </summary>
        /// <param name="claimId">The ID of the claim.</param>
        /// <returns>The claim details if found; otherwise, null.</returns>
        public static ClaimResponse GetClaimById(int claimId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                        SELECT claimId,
                               userId,
                               eventId,
                               categoryId,
                               amount,
                               expenseDate,
                               currentStatus,
                               createdDate
                        FROM ExpenseClaims
                        WHERE claimId = @claimId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@claimId", claimId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new ClaimResponse
                        {
                            claimId = reader.GetInt32("claimId"),
                            userId = reader.GetInt32("userId"),
                            eventId = reader.GetInt32("eventId"),
                            categoryId = reader.GetInt32("categoryId"),
                            amount = reader.GetDecimal("amount"),
                            expenseDate = reader.GetDateTime("expenseDate"),
                            currentStatus = (ClaimStatus)Enum.Parse(
                                    typeof(ClaimStatus),
                                    reader.GetString("currentStatus")
                                ),
                            createdDate = reader.GetDateTime("createdDate")
                        };
                    }
                }
            }
        }
    }
}