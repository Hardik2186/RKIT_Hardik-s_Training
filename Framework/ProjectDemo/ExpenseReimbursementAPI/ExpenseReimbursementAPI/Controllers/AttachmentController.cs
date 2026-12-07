using ExpenseReimbursementAPI.Authorization;
using ExpenseReimbursementAPI.Handlers;
using ExpenseReimbursementAPI.Models;
using ExpenseReimbursementAPI.Models.ENUM;
using ExpenseReimbursementAPI.Models.POCO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Web;
using System.Web.Http;

namespace ExpenseReimbursementAPI.Controllers
{
    [RoutePrefix("api/attachment")]
    public class AttachmentController : ApiController
    {
        private readonly AttachmentHandler attachmentHandler = new AttachmentHandler();

        /// <summary>
        /// Uploads an attachment for a claim.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>Upload response.</returns>
        [HttpPost]
        [Route("upload/{claimId}")]
        public Response Upload(int claimId)
        {
            Response validation = attachmentHandler.ValidationOnSave(claimId);

            if (!validation.success)
                return validation;

            HttpPostedFile file = HttpContext.Current.Request.Files[0];

            string folderPath = HttpContext.Current.Server.MapPath("~/Uploads/Claims/");

            Directory.CreateDirectory(folderPath);

            string fileName =Path.GetFileName(file.FileName);

            string uniqueFileName = Guid.NewGuid() + "_" + fileName;

            string filePath = Path.Combine(folderPath, uniqueFileName);

            file.SaveAs(filePath);

            string databasePath = "Uploads/Claims/" + uniqueFileName;

            int attachmentId = attachmentHandler.Save(claimId, fileName, databasePath);

            return new Response
            {
                success = true,
                message = "Attachment uploaded successfully.",
                data = new
                {
                    attachmentId = attachmentId
                }
            };
        }

        /// <summary>
        /// Gets attachments for a claim.
        /// </summary>
        /// <param name="claimId">Claim ID.</param>
        /// <returns>Attachment response.</returns>
        [HttpGet]
        [Route("claim/{claimId}")]
        public Response GetByClaimId(int claimId)
        {
            List<Attachments> attachments = attachmentHandler.GetByClaimId(claimId);

            return new Response
            {
                success = true,
                message = "Attachments fetched successfully.",
                data = attachments
            };
        }
    }
}