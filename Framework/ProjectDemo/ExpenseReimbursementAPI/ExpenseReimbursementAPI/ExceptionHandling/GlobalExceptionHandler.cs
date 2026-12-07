using System;
using System.Net;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Results;
using System.IO;
using System.Net.Http;
using ExpenseReimbursementAPI.Models;

namespace ExpenseReimbursementAPI.ExceptionHandling
{
    public class GlobalExceptionHandler : ExceptionHandler
    {
        public override void Handle(ExceptionHandlerContext context)
        {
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