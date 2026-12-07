using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Database
{
    public static class CategoryDB
    {
        /// <summary>
        /// Checks whether a category with the specified name already exists.
        /// </summary>
        /// <param name="categoryName">Name of the category to check.</param>
        /// <returns>True if the category exists; otherwise, false.</returns>
        public static bool CategoryExists(string categoryName)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Categories
                    WHERE categoryName = @categoryName";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@categoryName", categoryName);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Adds a new category to the Categories table.
        /// </summary>
        /// <param name="category">Category details to be added.</param>
        /// <returns>The ID of the newly created category.</returns>
        public static int AddCategory(Categories category)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Categories
                    (
                        categoryName
                    )
                    VALUES
                    (
                        @categoryName
                    );
                    SELECT LAST_INSERT_ID();";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@categoryName", category.categoryName);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Retrieves all categories from the database.
        /// </summary>
        /// <returns>List of all categories.</returns>
        public static List<Categories> GetAllCategories()
        {
            List<Categories> categories = new List<Categories>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT categoryId,categoryName
                    FROM Categories
                    ORDER BY categoryId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Categories
                            {
                                categoryId = reader.GetInt32("categoryId"),
                                categoryName = reader.GetString("categoryName")
                            });
                        }
                    }
                }
            }

            return categories;
        }
    }
}