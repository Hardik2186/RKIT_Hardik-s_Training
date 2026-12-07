using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpenseReimbursementAPI.Handlers
{
    public class EventHandler
    {
        /// <summary>
        /// Creates an event from the request.
        /// </summary>
        /// <param name="request">Event request.</param>
        /// <param name="createdByUserId">Creator user ID.</param>
        /// <returns>Event object.</returns>
        public Events Presave(EventRequest request, int createdByUserId)
        {
            return new Events
            {
                createdByUserId = createdByUserId,
                eventName = request.eventName,
                location = request.location,
                startDate = request.startDate,
                endDate = request.endDate
            };
        }

        /// <summary>
        /// Validates an event before saving.
        /// </summary>
        /// <param name="request">Event request.</param>
        /// <returns>Validation response.</returns>
        public Response ValidationOnSave(EventRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.eventName))
            {
                return new Response
                {
                    success = false,
                    message = "Event name is required."
                };
            }

            if (request.startDate > request.endDate)
            {
                return new Response
                {
                    success = false,
                    message = "Start date cannot be after end date."
                };
            }

            if (request.employeeIds == null || !request.employeeIds.Any())
            {
                return new Response
                {
                    success = false,
                    message = "At least one employee is required."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Saves an event and assigns employees.
        /// </summary>
        /// <param name="eventData">Event to save.</param>
        /// <param name="request">Event request.</param>
        /// <returns>New event ID.</returns>
        public int Save(Events eventData,EventRequest request)
        {
            return EventDB.AddEvent(eventData,request.employeeIds);
        }

        /// <summary>
        /// Gets events assigned to a user.
        /// </summary>
        /// <param name="userId">User ID.</param>
        /// <returns>List of events.</returns>
        public List<EventResponse> GetMyEvents(int userId)
        {
            return EventDB.GetMyEvents(userId);
        }
    }
}