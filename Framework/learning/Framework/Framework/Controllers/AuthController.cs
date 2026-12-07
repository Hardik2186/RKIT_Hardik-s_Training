using Framework.Handlers;
using Framework.Authorization;
using Framework.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Framework.Filters;

namespace Framework.Controllers
{
    /// <summary>
    /// Provides authentication-related API endpoints.
    /// </summary>
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private AuthHandler authHandler = new AuthHandler();

        /// <summary>
        /// Authenticates a user and returns a JWT token on successful login.
        /// </summary>
        /// <param name="loginRequest">Contains the user ID and password used for authentication.</param>
        /// <returns>The authentication response containing the login result and JWT token.</returns>
        [AllowAnonymous] // it is useful when controller is authorize
        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(LoginRequest loginRequest)
        {
            return Ok(authHandler.Login(loginRequest));
        }
    }
}
