using Framework.Authorization;
using Framework.ExceptionHandling;
using Framework.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace Framework
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            config.EnableCors();

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
           /* config.Routes.MapHttpRoute(
                name: "V1Api",
                routeTemplate: "api/v1/{controller}/{id}",
                defaults: new
                {
                    controller = "UsersV1",
                    id = RouteParameter.Optional
                }
            );

            config.Routes.MapHttpRoute(
                name: "V2Api",
                routeTemplate: "api/v2/{controller}/{id}",
                defaults: new
                {
                    controller = "UsersV2",
                    id = RouteParameter.Optional
                }
            );*/

            config.Services.Replace(typeof(IExceptionHandler), new GlobalExceptionHandler());

            config.Filters.Add(new JwtAuthorizeAttribute());
            config.Filters.Add(new LoggingFilterAttribute());
        }
    }
}
