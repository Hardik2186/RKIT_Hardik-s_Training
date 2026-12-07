using System.Web.Http;
using Framework.Handlers;
using Framework.Models.DTO;

namespace Framework.Controllers
{
    [RoutePrefix("api/redis-cache")]
    public class RedisCacheController : ApiController
    {
        private readonly RedisCacheHandler redisCacheHandler = new RedisCacheHandler();

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetData()
        {
            CacheDataResponse data = redisCacheHandler.GetData();

            return Ok(data);
        }

        [HttpDelete]
        [Route("")]
        public IHttpActionResult ClearCache()
        {
            redisCacheHandler.ClearCache();

            return Ok("Redis cache cleared.");
        }
    }
}