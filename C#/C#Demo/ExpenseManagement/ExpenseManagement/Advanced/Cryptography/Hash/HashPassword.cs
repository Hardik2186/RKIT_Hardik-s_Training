using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.Cryptography.Hash
{
    internal class HashPassword
    {
        /// /// <summary>
        /// Hashes a password using PBKDF2 with a randomly generated salt.
        /// </summary>
        public string PasswordHashing(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);

        }

        /// <summary>
        /// Verifies a password by generating a new hash using the stored salt and comparing the hashes.
        /// </summary>
        public void VerifyHash(string password,string hashedPassword)
        {
            string[] data = hashedPassword.Split(':');

            byte[] salt = Convert.FromBase64String(data[0]);
            byte[] hash = Convert.FromBase64String(data[1]);

            byte[] hashDuplicate = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );
            Console.WriteLine(Convert.ToBase64String(hash) + "-" +  Convert.ToBase64String(hashDuplicate));
            
            // if directly compare hash and hashDuplcate then it every time invalid because address of object every time is different.
            if(!CryptographicOperations.FixedTimeEquals(hash,hashDuplicate))
            {
                Console.WriteLine("Invlaid Credentials.");
            } else
            {
                Console.WriteLine("Welcome to Home Page.");
            }
        }

        /// <summary>
        /// Demonstrates password hashing and verification using PBKDF2 with SHA-256 and a random salt.
        /// </summary>
        public void Run()
        {
            string hashedPassword = PasswordHashing("Hardik@123");

            Console.Write("Enter Password : ");
            string password = Console.ReadLine();

            VerifyHash(password, hashedPassword);
        }
    }
}
