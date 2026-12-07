using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http;
using System.Web.Http.Results;

namespace ExpenseReimbursementAPI.Authorization
{
    public class JwtAuthenticationAttribute : Attribute, IAuthenticationFilter
    {
        public bool AllowMultiple => false;

        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            AuthenticationHeaderValue authorization = context.Request.Headers.Authorization;

            if (context.ActionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any())
            {
                return;
            }

            if (authorization == null || authorization.Scheme != "Bearer")
            {
                return;
            }

            try
            {
                string token = authorization.Parameter;

                string secretKey = ConfigurationManager.AppSettings["JwtSecretKey"];

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,

                    ValidateIssuer = true,
                    ValidIssuer = "ExpenseReimbursementAPI",

                    ValidateAudience = true,
                    ValidAudience = "ExpenseReimbursementAPI",

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var handler = new JwtSecurityTokenHandler();

                var principal = handler.ValidateToken(
                    token,
                    parameters,
                    out _
                );

                context.Principal = principal;
            }
            catch
            {
                context.ErrorResult = new UnauthorizedResult(
                    new List<AuthenticationHeaderValue>(),
                    context.Request
                );
            }

            await Task.CompletedTask;
        }

        public async Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
           // ChallengeAsync - "If authentication is required, tell the client which authentication scheme to use."
        }
    }
}