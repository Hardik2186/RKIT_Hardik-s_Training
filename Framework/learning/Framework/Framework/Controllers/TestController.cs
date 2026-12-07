using Framework.Handlers;
using Framework.Models.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Framework.Controllers
{
    /// <summary>
    /// Provides API endpoints for testing authenticated user operations and CORS configuration.
    /// </summary>
    //controller level cors but we write it in WebApiConfig then it become global
    [EnableCors(
        origins: "http://localhost:5500",
        headers:"*",
        methods:"*")]
    [RoutePrefix("api/test")]
    public class TestController : ApiController
    {
        /// <summary>
        /// Retrieves user details for the specified user ID.
        /// </summary>
        /// <param name="userId">The unique ID of the user to retrieve.</param>
        /// <returns>
        /// The user details if the user exists; otherwise, a NotFound response.
        /// </returns>
        [HttpGet]
        [Route("userdata")]
        public IHttpActionResult GetUser(int userId)
        {
            UserHandler userHandler = new UserHandler();
            Users user =userHandler.GetUserByUserId(userId);

            if(user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        /// <summary>
        /// Retrieves the current authenticated user's information from the JWT claims.
        /// </summary>
        /// <returns>The user ID, user name, and role ID of the authenticated user.</returns>
        [HttpGet]
        [Route("user")]
        [Authorize]
        public IHttpActionResult UserData()
        {
            ClaimsIdentity identity = User.Identity as ClaimsIdentity; // it repressent current user identity
            // as ClaisIdentity give us more specific identity about JWT claims 

            string userId = identity.FindFirst("userId").Value;
            string userName = identity.FindFirst("userName").Value;
            string roleId = identity.FindFirst("roleId").Value;

            return Ok(new {userId,userName,roleId});
        }
    }
}
