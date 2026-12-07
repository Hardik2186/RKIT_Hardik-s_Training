using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Framework.Authorization
{
    public class JwtAuthenticationAttribute : Attribute, IAuthenticationFilter
    {
        public bool AllowMultiple => false;

        public async System.Threading.Tasks.Task AuthenticateAsync(
            HttpAuthenticationContext context,
            System.Threading.CancellationToken cancellationToken)
        {
            AuthenticationHeaderValue header = context.Request.Headers.Authorization;

            if (header == null || header.Scheme != "Bearer")
                return;

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,

                    ValidateAudience = false,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes("your-secret-key-123456789")
                    ),

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(
                    header.Parameter,
                    validationParameters,
                    out _
                );

                context.Principal = principal;
            }
            catch
            {
                context.ErrorResult =
                    new System.Web.Http.Results.UnauthorizedResult(
                        new System.Net.Http.Headers.AuthenticationHeaderValue[]
                        {
                            new AuthenticationHeaderValue("Bearer")
                        },
                        context.Request
                    );
            }
        }

        public async System.Threading.Tasks.Task ChallengeAsync(
            HttpAuthenticationChallengeContext context,
            System.Threading.CancellationToken cancellationToken)
        {
        }
    }
}