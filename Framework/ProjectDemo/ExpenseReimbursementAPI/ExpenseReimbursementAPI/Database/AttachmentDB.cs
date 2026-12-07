using ExpenseReimbursementAPI.Models.POCO;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Database
{
    public static class AttachmentDB
    {
        /// <summary>
        /// Adds a new attachment for an expense claim.
        /// </summary>
        /// <param name="attachment">Attachment details to be added.</param>
        /// <returns>The ID of the newly created attachment.</returns>
        public static int AddAttachment(Attachments attachment)
        {
            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Attachments
                    (
                        claimId,
                        fileName,
                        filePath,
                        uploadDate
                    )
                    VALUES
                    (
                        @claimId,
                        @fileName,
                        @filePath,
                        @uploadDate
                    );
                    SELECT LAST_INSERT_ID();";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@claimId", attachment.claimId);
                    command.Parameters.AddWithValue("@fileName", attachment.fileName);
                    command.Parameters.AddWithValue("@filePath", attachment.filePath);
                    command.Parameters.AddWithValue("@uploadDate", attachment.uploadDate);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Retrieves all attachments associated with a specific claim.
        /// </summary>
        /// <param name="claimId">ID of the claim.</param>
        /// <returns>List of attachments associated with the claim.</returns>
        public static List<Attachments> GetByClaimId(int claimId)
        {
            List<Attachments> attachments = new List<Attachments>();

            using (MySqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT attachmentId,
                           claimId,
                           fileName,
                           filePath,
                           uploadDate
                    FROM Attachments
                    WHERE claimId = @claimId
                    ORDER BY attachmentId DESC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@claimId", claimId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attachments.Add(new Attachments
                            {
                                attachmentId = reader.GetInt32("attachmentId"),
                                claimId = reader.GetInt32("claimId"),
                                fileName = reader.GetString("fileName"),
                                filePath = reader.GetString("filePath"),
                                uploadDate = reader.GetDateTime("uploadDate")
                            });
                        }
                    }
                }
            }

            return attachments;
        }
    }
}