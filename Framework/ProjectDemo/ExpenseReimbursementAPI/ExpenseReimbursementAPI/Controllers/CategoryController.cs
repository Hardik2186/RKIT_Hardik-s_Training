using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using System.Collections.Generic;
using System.Web.Http;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/category")]
    public class CategoryController : ApiController
    {
        private readonly CategoryHandler categoryHandler = new CategoryHandler();

        /// <summary>
        /// Adds a new category.
        /// </summary>
        /// <param name="request">Category request.</param>
        /// <returns>Response with the new category ID.</returns>
        [HttpPost]
        [Route("add")]
        [RoleAuthorize(UserRoles.Admin)]
        public Response AddCategory(CategoryRequest request)
        {
            Categories category = categoryHandler.Presave(request);

            Response validation = categoryHandler.ValidationOnSave(category);

            if (!validation.success)
                return validation;

            int categoryId = categoryHandler.Save(category);

            return new Response
            {
                success = true,
                message = "Category created successfully.",
                data = new
                {
                    categoryId = categoryId
                }
            };
        }

        /// <summary>
        /// Gets all categories.
        /// </summary>
        /// <returns>Response containing all categories.</returns>
        [HttpGet]
        [Route("all")]
        public Response GetAllCategories()
        {
            List<Categories> categories = categoryHandler.GetAllCategories();

            return new Response
            {
                success = true,
                message = "Categories fetched successfully.",
                data = categories
            };
        }
    }
}