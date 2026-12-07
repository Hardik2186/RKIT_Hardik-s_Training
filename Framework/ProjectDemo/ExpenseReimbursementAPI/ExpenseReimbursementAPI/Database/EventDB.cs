using ExpenseReimbursementAPI.Models.DTO;
using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Database
{
    public static class EventDB
    {
        /// <summary>
        /// Adds a new event and assigns the specified employees to the event.
        /// </summary>
        /// <param name="eventData">Event details to be added.</param>
        /// <param name="employeeIds">List of employee IDs to assign to the event.</param>
        /// <returns>The ID of the newly created event.</returns>
        public static int AddEvent(Events eventData, List<int> employeeIds)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string eventQuery = @"
                            INSERT INTO Events
                            (
                                createdByUserId,
                                eventName,
                                location,
                                startDate,
                                endDate
                            )
                            VALUES
                            (
                                @createdByUserId,
                                @eventName,
                                @location,
                                @startDate,
                                @endDate
                            );

                            SELECT LAST_INSERT_ID();";

                        int eventId;

                        using (MySqlCommand command = new MySqlCommand(eventQuery,connection,transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@createdByUserId",eventData.createdByUserId);

                            command.Parameters.AddWithValue(
                                "@eventName", eventData.eventName);

                            command.Parameters.AddWithValue(
                                "@location", eventData.location);

                            command.Parameters.AddWithValue(
                                "@startDate", eventData.startDate);

                            command.Parameters.AddWithValue(
                                "@endDate", eventData.endDate);

                            eventId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        string employeeQuery = @"
                            INSERT INTO EventEmployees
                            (
                                eventId,
                                employeeId
                            )
                            VALUES
                            (
                                @eventId,
                                @employeeId
                            )";

                        foreach (int employeeId in employeeIds)
                        {
                            using (MySqlCommand command = new MySqlCommand(employeeQuery,connection,transaction))
                            {
                                command.Parameters.AddWithValue(
                                    "@eventId",eventId);

                                command.Parameters.AddWithValue(
                                    "@employeeId",employeeId);

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        return eventId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves all events assigned to a specific user.
        /// </summary>
        /// <param name="userId">ID of the user.</param>
        /// <returns>List of events assigned to the user.</returns>
        public static List<EventResponse> GetMyEvents(int userId)
        {
            List<EventResponse> events = new List<EventResponse>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                        SELECT e.eventId,
                               e.eventName,
                               e.location,
                               e.startDate,
                               e.endDate
                        FROM Events e
                        INNER JOIN EventEmployees ee
                            ON e.eventId = ee.eventId
                        WHERE ee.employeeId = @userId
                        ORDER BY e.startDate";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            events.Add(new EventResponse
                            {
                                eventId = reader.GetInt32("eventId"),
                                eventName = reader.GetString("eventName"),
                                location = reader.GetString("location"),
                                startDate = reader.GetDateTime("startDate"),
                                endDate = reader.GetDateTime("endDate")
                            });
                        }
                    }
                }
            }

            return events;
        }
    }
}