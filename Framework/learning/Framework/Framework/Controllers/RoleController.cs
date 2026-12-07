using Framework.Authorization;
using Framework.Models.ENUM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Framework.Controllers
{
    /// <summary>
    /// Provides role-based API endpoints for testing user authorization.
    /// </summary>
    [RoutePrefix("api/role")]
    public class RoleController : ApiController
    {
        /// <summary>
        /// Provides an endpoint accessible only to users with the Employee role.
        /// </summary>
        /// <returns>A response confirming access to the Employee route.</returns>
        [HttpGet]
        [Route("employee")]
        [RoleAuthorize(UserRoles.Employee)]
        public IHttpActionResult Employee()
        {
            return Ok("Employee route");
        }

        /// <summary>
        /// Provides an endpoint accessible only to users with the HR role.
        /// </summary>
        /// <returns>A response confirming access to the HR route.</returns>
        [HttpGet]
        [Route("hr")]
        [RoleAuthorize(UserRoles.HR)]
        public IHttpActionResult HR()
        {
            return Ok("HR route");
        }

        /// <summary>
        /// Provides an endpoint accessible only to users with the Accountant role.
        /// </summary>
        /// <returns>A response confirming access to the Accountant route.</returns>
        [HttpGet]
        [Route("accountant")]
        [RoleAuthorize(UserRoles.Accountant)]
        public IHttpActionResult Accountant()
        {
            return Ok("Accountant route");
        }

        /// <summary>
        /// Provides an endpoint accessible only to users with the Admin role.
        /// </summary>
        /// <returns>A response confirming access to the Admin route.</returns>
        [HttpGet]
        [Route("admin")]
        [RoleAuthorize(UserRoles.Admin)]
        public IHttpActionResult Admin()
        {
            return Ok("Admin route");
        }
    }
}
