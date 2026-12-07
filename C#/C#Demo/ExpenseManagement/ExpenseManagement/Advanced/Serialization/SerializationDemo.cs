using System;
using System.Text.Json;
using System.Xml.Serialization;
using System.IO;
using ExpenseManagement.Advanced.ORM.Entities;

namespace ExpenseManagement.Advanced.Serialization
{
    public class SerializationDemo
    {
        /// <summary>
        /// Demonstrates JSON and XML serialization and deserialization of an expense claim.
        /// </summary>
        public void Run()
        {
            ExpenseClaim claim = new ExpenseClaim
            {
                ClaimID = 101,
                Amount = 2500.75m,
                ExpenseDate = new DateTime(2026, 8, 18),
                Status = "Submitted",
                InternalNote = "For HR review"
            };

            // JSON
            string json = JsonSerializer.Serialize(
                claim,
                new JsonSerializerOptions{
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            Console.WriteLine("JSON:");
            Console.WriteLine(json);

            ExpenseClaim jsonResult = JsonSerializer.Deserialize<ExpenseClaim>(json);

            Console.WriteLine("\nJSON Deserialized:");
            Console.WriteLine(jsonResult.ClaimID);
            Console.WriteLine(jsonResult.Amount);

            // XML
            XmlSerializer serializer = new XmlSerializer(typeof(ExpenseClaim));

            string xml;

            using (StringWriter writer = new StringWriter())
            {
                serializer.Serialize(writer, claim); // xmlSerializer takes data in TextWriter format
                xml = writer.ToString();
            }

            Console.WriteLine("\nXML:");
            Console.WriteLine(xml);

            ExpenseClaim xmlResult;

            using (StringReader reader = new StringReader(xml))
            {
                xmlResult = (ExpenseClaim)serializer.Deserialize(reader);
            }

            Console.WriteLine("\nXML Deserialized:");
            Console.WriteLine(xmlResult.ClaimID);
            Console.WriteLine(xmlResult.Amount);
        }
    }
}