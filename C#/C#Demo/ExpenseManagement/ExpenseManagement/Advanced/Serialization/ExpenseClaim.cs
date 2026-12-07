using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace ExpenseManagement.Advanced.Serialization
{
    public class ExpenseClaim
    {
        [JsonPropertyName("claim_id")]
        [XmlElement("ClaimID")]
        public int ClaimID { get; set; }

        [XmlAttribute("Amount")]
        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        public string Status { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public string InternalNote { get; set; }
    }
}