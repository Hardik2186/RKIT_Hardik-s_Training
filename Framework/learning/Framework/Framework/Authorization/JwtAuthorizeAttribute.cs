using Microsoft.IdentityModel.Tokens;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace Framework.Authorization
{
    public class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            AuthenticationHeaderValue header = actionContext.Request.Headers.Authorization;

            if (header == null || header.Scheme != "Bearer")
                return false;

            try
            {
                string key = ConfigurationManager.AppSettings["JwtSecretKey"];

                TokenValidationParameters parameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                };

                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

                ClaimsPrincipal principal = handler.ValidateToken(
                    header.Parameter,
                    parameters,
                    out _
                );

                actionContext.RequestContext.Principal = principal;

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}