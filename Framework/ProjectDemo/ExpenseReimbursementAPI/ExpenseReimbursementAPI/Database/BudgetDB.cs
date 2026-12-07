using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Database
{
    public static class BudgetDB
    {
        /// <summary>
        /// Checks whether a budget already exists for the specified event and category.
        /// </summary>
        /// <param name="eventId">ID of the event.</param>
        /// <param name="categoryId">ID of the expense category.</param>
        /// <returns>True if the budget exists; otherwise, false.</returns>
        public static bool BudgetExists(int eventId, int categoryId)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Budgets
                    WHERE eventId = @eventId
                      AND categoryId = @categoryId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@eventId", eventId);
                    command.Parameters.AddWithValue("@categoryId", categoryId);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Adds a new budget for an event and category.
        /// </summary>
        /// <param name="budget">Budget details to be added.</param>
        /// <returns>The ID of the newly created budget.</returns>
        public static int AddBudget(Budgets budget)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Budgets
                    (
                        eventId,
                        categoryId,
                        budgetAmount
                    )
                    VALUES
                    (
                        @eventId,
                        @categoryId,
                        @budgetAmount
                    );
                    SELECT LAST_INSERT_ID();";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@eventId", budget.eventId);
                    command.Parameters.AddWithValue("@categoryId", budget.categoryId);
                    command.Parameters.AddWithValue("@budgetAmount", budget.budgetAmount);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Retrieves all budgets for a specific event.
        /// </summary>
        /// <param name="eventId">ID of the event.</param>
        /// <returns>List of budgets assigned to the event.</returns>
        public static List<Budgets> GetEventBudgets(int eventId)
        {
            List<Budgets> budgets = new List<Budgets>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT budgetId,
                           eventId,
                           categoryId,
                           budgetAmount
                    FROM Budgets
                    WHERE eventId = @eventId
                    ORDER BY budgetId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@eventId", eventId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            budgets.Add(new Budgets
                            {
                                budgetId = reader.GetInt32("budgetId"),
                                eventId = reader.GetInt32("eventId"),
                                categoryId = reader.GetInt32("categoryId"),
                                budgetAmount = reader.GetDecimal("budgetAmount")
                            });
                        }
                    }
                }
            }

            return budgets;
        }
    }
}