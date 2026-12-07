using Framework.Database;
using Framework.Models;
using Framework.Models.DTO;
using Framework.Models.POCO;
using ServiceStack.OrmLite;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Net.PeerToPeer;
using System.Web.Security;
using System.Data;

namespace Framework.Handlers
{
    public class AuthHandler
    {
        /// <summary>
        /// Authenticates a user using the provided login credentials and generates a JWT token on successful authentication.
        /// </summary>
        /// <param name="loginRequest">Contains the user ID and password provided for authentication.</param>
        /// <returns>
        /// A response containing the authentication result and JWT token if the login is successful;
        /// otherwise, an error message indicating invalid credentials.
        /// </returns>
        public Response Login(LoginRequest loginRequest)
        {
            Response response = new Response();

            int userId, roleId;
            string userName;

            using (IDbConnection db = new DbConnection().GetOrmLiteConnection().Open())
            {

                Users user = db.Single<Users>(u => (u.userId == loginRequest.userId) && u.isActive);

                if (user == null || user.passwordHash != loginRequest.password)
                {
                    response.success = false;
                    response.message = "Invalid Credentials";
                    return response;
                }

                userId = user.userId;
                userName = user.userName;
                roleId = user.roleId;
            }

            Claim[] claims = new[]
            {
                new Claim("userId", userId.ToString()),
                new Claim("userName", userName),
                new Claim("roleId", roleId.ToString())
            };

            SymmetricSecurityKey key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    ConfigurationManager.AppSettings["JwtSecretKey"]
                )
            );

            SigningCredentials credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            response.success = true;
            response.message = "Login Successfully";
            response.data = new
            {
                token = tokenString
            };

            return response;
        }
    }
}