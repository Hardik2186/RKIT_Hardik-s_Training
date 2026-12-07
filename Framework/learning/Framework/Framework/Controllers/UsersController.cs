using System.Linq;
using System.Web.Http;
using Framework.Handlers;
using Framework.Models.DTO.V1;
using Framework.Models.DTO.V2;

namespace Framework.Controllers
{
    [RoutePrefix("api/users")]
    public class UsersController : ApiController
    {
        private readonly UsersHandler usersHandler = new UsersHandler();

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetUser()
        {
            var version = Request.Headers.GetValues("X-API-Version").FirstOrDefault();

            var user = usersHandler.GetUser();

            if (version == "1")
            {
                var response = new UserResponseV1
                {
                    userId = user.id,
                    userName = user.name
                };

                return Ok(response);
            }

            if (version == "2")
            {
                var response = new UserResponseV2
                {
                    id = user.id,
                    name = user.name,
                    role = user.role
                };

                return Ok(response);
            }

            return BadRequest("Unsupported API version.");
        }
    }
}