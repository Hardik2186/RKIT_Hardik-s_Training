using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.ExceptionHandling;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace ExpenseReimbursementAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services


            // Web API routes
            config.MapHttpAttributeRoutes();


            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            config.Formatters.JsonFormatter.SerializerSettings.Converters.Add(
                new Newtonsoft.Json.Converters.StringEnumConverter()
            );

            config.Filters.Add(new JwtAuthenticationAttribute());

            config.Services.Replace(
               typeof(IExceptionHandler),
               new GlobalExceptionHandler()
           );
        }
    }
}
