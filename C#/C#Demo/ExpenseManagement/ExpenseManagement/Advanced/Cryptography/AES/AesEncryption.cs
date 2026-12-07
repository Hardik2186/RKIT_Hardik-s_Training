using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Cryptography.AES
{
    internal class AesEncryption
    {
        /// <summary>
        /// Demonstrates AES-256 encryption and decryption of a plain text message.
        /// </summary>
        public static void Run()
        {
            string plainText = "Expense claim amount is 5000";

            using Aes aes = Aes.Create();

            aes.KeySize = 256;
            aes.GenerateKey();
            aes.GenerateIV();

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            // Encrypt
            using ICryptoTransform encryptor = aes.CreateEncryptor();
            byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            string encryptedText = Convert.ToBase64String(encryptedBytes);

            Console.WriteLine("Original: " + plainText);
            Console.WriteLine("Encrypted: " + encryptedText);

            // Decrypt
            using ICryptoTransform decryptor = aes.CreateDecryptor();
            byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);

            Console.WriteLine("Decrypted: " + decryptedText);
        }
    }
}
