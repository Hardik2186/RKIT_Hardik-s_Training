using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using ExpenseReimbursementAPI.Models.ENUM;
using System.Web.Http;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/employee")]
    public class EmployeeController : ApiController
    {
        private readonly EmployeeHandler employeeHandler = new EmployeeHandler();

        /// <summary>
        /// Adds a new employee.
        /// </summary>
        /// <param name="request">Employee request.</param>
        /// <returns>Response with the new user ID.</returns>
        [HttpPost]
        [Route("add")]
        [RoleAuthorize(UserRoles.HR)]
        public Response AddEmployee(EmployeeRequest request)
        {
            Users employee = employeeHandler.Presave(request);

            Response validation = employeeHandler.ValidationOnSave(employee);

            if (!validation.success)
                return validation;

            int userId = employeeHandler.Save(employee);

            return new Response
            {
                success = true,
                message = "Employee created successfully.",
                data = new
                {
                    userId = userId
                }
            };
        }

        /// <summary>
        /// Gets an employee by ID.
        /// </summary>
        /// <param name="userId">User ID.</param>
        /// <returns>Response containing the employee.</returns>
        [HttpGet]
        [Route("{userId:int}")]
        [RoleAuthorize(UserRoles.HR)]
        public Response GetEmployeeById(int userId)
        {
            var employee = employeeHandler.GetEmployeeById(userId);

            if (employee == null)
            {
                return new Response
                {
                    success = false,
                    message = "Employee not found."
                };
            }

            return new Response
            {
                success = true,
                message = "Employee fetched successfully.",
                data = employee
            };
        }
    }
}