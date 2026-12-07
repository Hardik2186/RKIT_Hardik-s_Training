using System;
using System.Security.Cryptography;
using System.Text;

namespace ExpenseManagement.Cryptography.Rsa
{
    public class RsaDemo
    {
        /// <summary>
        /// Demonstrates RSA-2048 encryption and decryption using OAEP padding with SHA-256.
        /// </summary>
        public static void Run()
        {
            string plainText = "Expense claim amount is 5000";

            using RSA rsa = RSA.Create(2048);

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            // Get public and private keys
            RSAParameters publicKey = rsa.ExportParameters(false);
            RSAParameters privateKey = rsa.ExportParameters(true);

            // Encrypt using public key
            using RSA rsaPublic = RSA.Create();
            rsaPublic.ImportParameters(publicKey);

            byte[] encryptedBytes = rsaPublic.Encrypt(plainBytes,RSAEncryptionPadding.OaepSHA256);
            //RSAEncryptionPadding - it add somme padd(data) so for same PT algorithm doesn't generate same CT

            Console.WriteLine("Original: " + plainText);
            Console.WriteLine("Encrypted: " + Convert.ToBase64String(encryptedBytes));

            // Decrypt using private key
            using RSA rsaPrivate = RSA.Create();
            rsaPrivate.ImportParameters(privateKey);

            byte[] decryptedBytes = rsaPrivate.Decrypt(encryptedBytes, RSAEncryptionPadding.OaepSHA256);

            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);

            Console.WriteLine("Decrypted: " + decryptedText);
        }
    }
}