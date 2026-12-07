using System;
using System.Security.Cryptography;
using System.Text;

namespace ExpenseManagement.Cryptography.HMAC
{
    public class HmacDemo
    {
        /// <summary>
        /// Demonstrates HMAC-SHA256 generation and verification using a secret key.
        /// </summary>
        public void Run()
        {
            string message = "ClaimId=101&Amount=5000";

            byte[] key = RandomNumberGenerator.GetBytes(32);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            byte[] hmac;

            using (HMACSHA256 hmacSha256 = new HMACSHA256(key))
            {
                hmac = hmacSha256.ComputeHash(messageBytes);
            }

            Console.WriteLine("Message: " + message);
            Console.WriteLine("HMAC: " + Convert.ToBase64String(hmac));

            // Verify
            byte[] receivedMessageBytes = Encoding.UTF8.GetBytes(message);

            byte[] receivedHmac;

            using (HMACSHA256 hmacSha256 = new HMACSHA256(key))
            {
                receivedHmac =
                    hmacSha256.ComputeHash(receivedMessageBytes);
            }

            bool isValid = CryptographicOperations.FixedTimeEquals(
                hmac,
                receivedHmac);

            Console.WriteLine("HMAC Valid: " + isValid);
        }
    }
}