using System;
using System.Collections.Generic;

namespace ExpenseReimbursementAPI.Models.DTO
{
    public class EventRequest
    {
        public string eventName { get; set; }
        public string location { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public List<int> employeeIds { get; set; }
    }
}