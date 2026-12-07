using System.Web.Http;
using Framework.Handlers;
using Framework.Models.DTO.V1;

namespace Framework.Controllers
{
    [RoutePrefix("api/v1/users")]
    public class UsersV1Controller : ApiController
    {
        private readonly UsersHandler usersHandler = new UsersHandler();

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetUser()
        {
            var user = usersHandler.GetUser();

            var response = new UserResponseV1
            {
                userId = user.id,
                userName = user.name
            };

            return Ok(response);
        }
    }
}