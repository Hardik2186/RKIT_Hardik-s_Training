using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using Framework.Models;

namespace Framework.Filters
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            context.Response = context.Request.CreateResponse(
                HttpStatusCode.InternalServerError,
                new Response
                {
                    success = false,
                    message = "Something went wrong."
                }
            );
        }
        //ExecuteExceptionFilterAsync
    }
}