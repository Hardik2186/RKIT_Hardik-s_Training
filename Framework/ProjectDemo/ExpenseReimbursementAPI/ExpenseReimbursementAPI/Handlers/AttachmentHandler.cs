using ExpenseReimbursementAPI.Database;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.POCO;
using System;
using System.Collections.Generic;
using System.Web;

namespace ExpenseReimbursementAPI.Handlers
{
    public class AttachmentHandler
    {
        /// <summary>
        /// Validates the attachment request before saving a file.
        /// </summary>
        /// <param name="claimId">ID of the claim to which the file will be attached.</param>
        /// <returns>Validation response indicating whether the attachment can be saved.</returns>
        public Response ValidationOnSave(int claimId)
        {
            HttpRequest request = HttpContext.Current.Request;

            if (claimId <= 0)
            {
                return new Response
                {
                    success = false,
                    message = "Invalid claim ID."
                };
            }

            if (request.Files.Count == 0)
            {
                return new Response
                {
                    success = false,
                    message = "File is required."
                };
            }

            HttpPostedFile file = request.Files[0];

            if (file.ContentLength == 0)
            {
                return new Response
                {
                    success = false,
                    message = "File cannot be empty."
                };
            }

            return new Response
            {
                success = true
            };
        }

        /// <summary>
        /// Creates and saves an attachment for an expense claim.
        /// </summary>
        /// <param name="claimId">ID of the claim.</param>
        /// <param name="fileName">Name of the uploaded file.</param>
        /// <param name="filePath">Path where the file is stored.</param>
        /// <returns>The ID of the newly created attachment.</returns>
        public int Save(int claimId, string fileName, string filePath)
        {
            Attachments attachment = new Attachments
            {
                claimId = claimId,
                fileName = fileName,
                filePath = filePath,
                uploadDate = DateTime.Now
            };

            return AttachmentDB.AddAttachment(attachment);
        }

        /// <summary>
        /// Retrieves all attachments associated with a specific claim.
        /// </summary>
        /// <param name="claimId">ID of the claim.</param>
        /// <returns>List of attachments associated with the claim.</returns>
        public List<Attachments> GetByClaimId(int claimId)
        {
            return AttachmentDB.GetByClaimId(claimId);
        }
    }
}