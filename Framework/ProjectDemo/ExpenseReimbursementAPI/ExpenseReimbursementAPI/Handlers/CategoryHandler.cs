using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Handlers
{
    public class CategoryHandler
    {
        /// <summary>
        /// Creates a category from the request.
        /// </summary>
        /// <param name="request">Category request.</param>
        /// <returns>Category object.</returns>
        public Categories Presave(CategoryRequest request)
        {
            return new Categories
            {
                categoryName = request.categoryName
            };
        }

        /// <summary>
        /// Validates a category before saving.
        /// </summary>
        /// <param name="category">Category to validate.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(Categories category)
        {
            if (string.IsNullOrWhiteSpace(category.categoryName))
            {
                return new Response
                {
                    success = false,
                    message = "Category name is required."
                };
            }

            if (CategoryDB.CategoryExists(category.categoryName))
            {
                return new Response
                {
                    success = false,
                    message = "Category already exists."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Saves a category.
        /// </summary>
        /// <param name="category">Category to save.</param>
        /// <returns>New category ID.</returns>
        public int Save(Categories category)
        {
            return CategoryDB.AddCategory(category);
        }

        /// <summary>
        /// Gets all categories.
        /// </summary>
        /// <returns>List of categories.</returns>
        public List<Categories> GetAllCategories()
        {
            return CategoryDB.GetAllCategories();
        }
    }
}