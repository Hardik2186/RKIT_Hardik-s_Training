using System;
using System.Diagnostics;
using System.Web.Http.Filters;

namespace Framework.Filters
{
    public class LoggingFilterAttribute : ActionFilterAttribute
    {
        private Stopwatch stopwatch;

        public override void OnActionExecuting(
            System.Web.Http.Controllers.HttpActionContext actionContext)
        {
            stopwatch = Stopwatch.StartNew();

            Console.WriteLine(
                "Action started: " +
                actionContext.ActionDescriptor.ActionName
            );
        }

        public override void OnActionExecuted(
            HttpActionExecutedContext actionExecutedContext)
        {
            stopwatch.Stop();

            Console.WriteLine(
                "Action completed in: " +
                stopwatch.ElapsedMilliseconds +
                " ms"
            );
        }
    }
}