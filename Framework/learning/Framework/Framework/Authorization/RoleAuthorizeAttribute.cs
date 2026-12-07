using Framework.Models.ENUM;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace Framework.Authorization
{
    /// <summary>
    /// Provides custom role-based authorization using the role ID stored in the authenticated user's JWT claims.
    /// </summary>
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly int requiredRoleId;

        /// <summary>
        /// Initializes the authorization attribute with the required role ID.
        /// </summary>
        /// <param name="roleId">The role ID required to access the decorated API endpoint.</param>
        public RoleAuthorizeAttribute(UserRoles role)
        {
            requiredRoleId = (int)role;
        }

        /// <summary>
        /// Determines whether the current authenticated user has the required role.
        /// </summary>
        /// <param name="actionContext">The context of the HTTP action being authorized.</param>
        /// <returns>True if the user is authenticated and has the required role; otherwise, false.</returns>
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            ClaimsPrincipal user = actionContext.RequestContext.Principal as ClaimsPrincipal;

            if (user == null || !user.Identity.IsAuthenticated)
                return false;

            Claim roleClaim = user.Claims.FirstOrDefault(c => c.Type == "roleId");

            if (roleClaim == null)
                return false;

            return roleClaim.Value == requiredRoleId.ToString();
        }
    }
}