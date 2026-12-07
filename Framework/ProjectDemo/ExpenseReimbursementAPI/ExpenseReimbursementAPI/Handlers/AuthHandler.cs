using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExpenseReimbursementAPI.Authentication;
using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseReimbursementAPI.Handlers
{
    public class AuthHandler
    {
        private readonly IPasswordHasher passwordHasher = new PasswordHasher();

        /// <summary>
        /// Validates login credentials and generates a JWT token.
        /// </summary>
        /// <param name="request">Login credentials containing user ID and password.</param>
        /// <returns>Response containing the JWT token and user information if login is successful.</returns>
        public Response Login(LoginRequest request)
        {
            if (request == null || request.userId <= 0 || string.IsNullOrEmpty(request.password))
            {
                return new Response
                {
                    success = false,
                    message = "User ID and password are required."
                };
            }

            Users user = GetUserDB.GetUserById(request.userId);

            if (user == null || !passwordHasher.Verify(request.password, user.passwordHash))
            {
                return new Response
                {
                    success = false,
                    message = "Invalid user ID or password."
                };
            }

            string token = GenerateToken(user.userId, user.userName, user.roleId);

            return new Response
            {
                success = true,
                message = "Login successful.",
                data = new
                {
                    token = token,
                    userId = user.userId,
                    userName = user.userName,
                    roleId = user.roleId
                }
            };
        }

        /// <summary>
        /// Generates a JWT token containing the user's identity and role information.
        /// </summary>
        /// <param name="userId">ID of the user.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="roleId">Role ID of the user.</param>
        /// <returns>Generated JWT token as a string.</returns>
        private string GenerateToken(int userId, string userName, int roleId)
        {
            string secretKey = ConfigurationManager.AppSettings["JwtSecretKey"];

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)); // wrap it in security object of .net

            SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            Claim[] claims = new[]
            {
                new Claim("userId", userId.ToString()),
                new Claim("userName", userName),
                new Claim("roleId", roleId.ToString())
            };

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: ConfigurationManager.AppSettings["Issuer"],
                audience: ConfigurationManager.AppSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}