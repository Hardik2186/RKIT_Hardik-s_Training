using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExpenseReimbursementAPI.Models.POCO
{
    public class Events
    {
        [AutoIncrement]
        public int eventId { get; set; }
        public int createdByUserId { get; set; }
        public string eventName { get; set; }
        public string location { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
    }
}