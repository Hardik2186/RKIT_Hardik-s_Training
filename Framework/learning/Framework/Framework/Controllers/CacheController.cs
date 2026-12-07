using System.Linq;
using System.Net;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using Framework.Handlers;
using Framework.Models.DTO;


namespace Framework.Controllers
{
    [RoutePrefix("api/cache")]
    public class CacheController : ApiController
    {
        private readonly CacheHandler cacheHandler = new CacheHandler();

        [HttpGet]
        [Route("browser")]
        public HttpResponseMessage GetBrowserCache()
        {
            CacheDataResponse data = cacheHandler.GetCacheData();

            HttpResponseMessage response = Request.CreateResponse(data);

            response.Headers.CacheControl = new CacheControlHeaderValue
            {
                MaxAge = System.TimeSpan.FromSeconds(60)
            };

            return response;
        }

        [HttpGet]
        [Route("etag")]
        public HttpResponseMessage GetETag()
        {
            CacheDataResponse data = cacheHandler.GetETagData();

            string etag = "\"12345\"";

            if (Request.Headers.IfNoneMatch.Any(x => x.Tag == etag))
            {
                return Request.CreateResponse(HttpStatusCode.NotModified);
            }

            HttpResponseMessage response = Request.CreateResponse(data);

            response.Headers.ETag = new EntityTagHeaderValue(etag);
            response.Headers.CacheControl = new CacheControlHeaderValue
            {
                Private = true,
                MaxAge = TimeSpan.FromSeconds(60)
            };

            return response;
        }

        [HttpGet]
        [Route("server")]
        public IHttpActionResult GetServerCache()
        {
            CacheDataResponse data = cacheHandler.GetServerCacheData();

            return Ok(data);
        }

        [HttpGet]
        [Route("view")]
        public IHttpActionResult ViewCache()
        {
            CacheDataResponse data = cacheHandler.GetCachedData();

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        /*private readonly RedisCache redisCache = new RedisCache();

        [HttpGet]
        [Route("redis/set")]
        public IHttpActionResult SetRedis()
        {
            redisCache.Set("test", "Hello Redis");

            return Ok("Data stored in Redis");
        }

        [HttpGet]
        [Route("redis/get")]
        public IHttpActionResult GetRedis()
        {
            string data = redisCache.Get("test");

            return Ok(data);
        }*/
    }
}