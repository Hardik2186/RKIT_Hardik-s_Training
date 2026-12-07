using System.Web.Http;
using Framework.Handlers;
using Framework.Models.DTO.V2;

namespace Framework.Controllers
{
    [RoutePrefix("api/v2/users")]
    public class UsersV2Controller : ApiController
    {
        private readonly UsersHandler usersHandler = new UsersHandler();

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetUser()
        {
            var user = usersHandler.GetUser();

            var response = new UserResponseV2
            {
                id = user.id,
                name = user.name,
                role = user.role
            };

            return Ok(response);
        }
    }
}