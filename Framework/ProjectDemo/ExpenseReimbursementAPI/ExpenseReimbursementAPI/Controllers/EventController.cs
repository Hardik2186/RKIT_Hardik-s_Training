using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using System.Collections.Generic;
using System.Security.Claims;
using System.Web.Http;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/event")]
    public class EventController : ApiController
    {
        private readonly EventHandler eventHandler = new EventHandler();

        /// <summary>
        /// Adds a new event.
        /// </summary>
        /// <param name="request">Event request.</param>
        /// <returns>Response with the new event ID.</returns>
        [HttpPost]
        [Route("add")]
        [RoleAuthorize(UserRoles.HR)]
        public Response AddEvent(EventRequest request)
        {
            ClaimsPrincipal user = RequestContext.Principal as ClaimsPrincipal;

            int userId = int.Parse(user.FindFirst("userId").Value);

            Events eventData = eventHandler.Presave(request, userId);

            Response validation = eventHandler.ValidationOnSave(request);

            if (!validation.success)
                return validation;

            int eventId = eventHandler.Save(eventData, request);

            return new Response
            {
                success = true,
                message = "Event created successfully.",
                data = new
                {
                    eventId = eventId
                }
            };
        }

        /// <summary>
        /// Gets events assigned to the logged-in user.
        /// </summary>
        /// <returns>Response containing the user's events.</returns>
        [HttpGet]
        [Route("my-events")]
        public Response GetMyEvents()
        {
            ClaimsPrincipal user = RequestContext.Principal as ClaimsPrincipal;

            int userId = int.Parse(user.FindFirst("userId").Value);

            List<EventResponse> events = eventHandler.GetMyEvents(userId);

            return new Response
            {
                success = true,
                message = "Events fetched successfully.",
                data = events
            };
        }
    }
}