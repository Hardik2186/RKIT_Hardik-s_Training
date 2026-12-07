using System.Web.Http;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly AuthHandler authHandler = new AuthHandler();

        /// <summary>
        /// Authenticates a user and returns a JWT token.
        /// </summary>
        /// <param name="request">User's Request </param>
        /// <returns>Return response with Token,If Login successfully</returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("login")]
        public Response Login(LoginRequest request)
        {
            return authHandler.Login(request);
        }
    }
}