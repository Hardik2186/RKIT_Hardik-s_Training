namespace ExpenseReimbursementAPI.Models
{
    public class Response
    {
        public bool success { get; set; }
        public string message { get; set; }
        public object data { get; set; }
    }
}