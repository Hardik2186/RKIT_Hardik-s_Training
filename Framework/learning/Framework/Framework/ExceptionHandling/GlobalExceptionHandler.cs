using Framework.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Results;

namespace Framework.ExceptionHandling
{
    /// <summary>
    /// Handles unhandled exceptions globally in the API and returns a standard error response.
    /// </summary>
    public class GlobalExceptionHandler : ExceptionHandler
    {
        public override void Handle(ExceptionHandlerContext context)
        {
            Exception ex = context.Exception;

            string log = DateTime.Now + Environment.NewLine +
                         ex.ToString() + Environment.NewLine +
                         "--------------------------------" + Environment.NewLine; // it's for server/developers

            // Append the error details to the exception log file.
            File.AppendAllText("C:\\Users\\hardik.h\\source\\repos\\Framework\\Framework\\ExceptionHandling\\error.txt", log);


            //this is final response that i want to return
            context.Result = new ResponseMessageResult(
                context.Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    new Response
                    {
                        success = false,
                        message = "An unexpected error occurred."
                    }
                )
            );
        }
    }
}