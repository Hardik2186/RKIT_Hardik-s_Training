using ExpenseReimbursementAPI.Authentication;
using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using System;

namespace ExpenseReimbursementAPI.Handlers
{
    public class EmployeeHandler
    {
        private readonly IPasswordHasher passwordHasher = new PasswordHasher();

        /// <summary>
        /// Creates an employee from the request.
        /// </summary>
        /// <param name="request">Employee request.</param>
        /// <returns>Employee object.</returns>
        public Users Presave(EmployeeRequest request)
        {
            return new Users
            {
                userName = request.userName,
                email = request.email,
                passwordHash = passwordHasher.Hash(request.password),
                department = request.department,
                managerId = request.managerId,
                roleId = request.roleId,
                isActive = true,
                createdDate = DateTime.Now
            };
        }

        /// <summary>
        /// Validates an employee before saving.
        /// </summary>
        /// <param name="employee">Employee to validate.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(Users employee)
        {
            if (string.IsNullOrWhiteSpace(employee.userName))
            {
                return new Response
                {
                    success = false,
                    message = "User name is required."
                };
            }

            if (string.IsNullOrWhiteSpace(employee.email))
            {
                return new Response
                {
                    success = false,
                    message = "Email is required."
                };
            }

            /*if (employee.roleId < 1 || employee.roleId > 4)
            {
                return new Response
                {
                    success = false,
                    message = "Invalid role."
                };
            }*/

            if (employee.managerId.HasValue && !EmployeeDB.UserExists(employee.managerId.Value))
            {
                return new Response
                {
                    success = false,
                    message = "Manager does not exist."
                };
            }

            if (EmployeeDB.EmailExists(employee.email))
            {
                return new Response
                {
                    success = false,
                    message = "Email already exists."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Saves an employee.
        /// </summary>
        /// <param name="employee">Employee to save.</param>
        /// <returns>New employee ID.</returns>
        public int Save(Users employee)
        {
            return EmployeeDB.AddEmployee(employee);
        }

        /// <summary>
        /// Gets an employee by ID.
        /// </summary>
        /// <param name="userId">User ID.</param>
        /// <returns>Employee response.</returns>
        public EmployeeResponse GetEmployeeById(int userId)
        {
            var employee = GetUserDB.GetUserById(userId);

            if (employee == null)
                return null;

            return new EmployeeResponse
            {
                userId = employee.userId,
                userName = employee.userName,
                email = employee.email,
                department = employee.department,
                managerId = employee.managerId,
                roleId = employee.roleId,
                isActive = employee.isActive,
                createdDate = employee.createdDate
            };
        }
    }
}