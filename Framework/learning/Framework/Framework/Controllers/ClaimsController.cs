using Framework.Handlers;
using System.Web.Http;

namespace Framework.Controllers
{
    /// <summary>
    /// Provides API endpoints for expense claim operations.
    /// </summary>
    [RoutePrefix("api/claims")]
    public class ClaimsController : ApiController
    {
        private readonly ClaimHandler handler = new ClaimHandler();

        /// <summary>
        /// Tests the global exception handling by triggering a database operation that may throw an exception.
        /// </summary>
        /// <returns>The result of the test operation.</returns>
        [HttpGet]
        [Route("test-exception")]
        public IHttpActionResult TestException()
        {
            handler.TestException();

            return Ok("Success");
        }
    }
}