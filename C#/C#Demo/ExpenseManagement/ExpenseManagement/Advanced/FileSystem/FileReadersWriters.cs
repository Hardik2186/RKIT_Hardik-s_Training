using System;
using System.IO;
using System.Text;

namespace ExpenseManagement.Advanced.FileSystem
{
    public class FileReadersWriters
    {
        /// <summary>
        /// Demonstrates reading and writing text and binary data using StreamReader,
        /// StreamWriter, BinaryReader, and BinaryWriter.
        /// </summary>
        public void Run()
        {
            string dataDirectory = Path.Combine("C:\\Users\\hardik.h\\source\\repos\\ExpenseManagement\\ExpenseManagement", "FileReaderWriter");
            Directory.CreateDirectory(dataDirectory);

            // Keywords
            // TODO: Add validation
            // HACK: Temporary solution
            // UNDONE: Complete this later

            string textFilePath = Path.Combine(dataDirectory, "ReaderWriter.txt");
            string binaryFilePath = Path.Combine(dataDirectory, "ExpenseData.dat");

            StreamWriterDemo(textFilePath);
            StreamReaderDemo(textFilePath);
            BinaryWriterDemo(binaryFilePath);
            BinaryReaderDemo(binaryFilePath);
        }

        /// <summary>
        /// Writes text data to a file using StreamWriter.
        /// </summary>
        private void StreamWriterDemo(string filePath)
        {
            // StreamWriter writes text into a file
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.Write("Expense Management");
                writer.WriteLine();
                writer.WriteLine("ExpenseId: 101");
                writer.WriteLine("Category: Travel");
                writer.WriteLine("Amount: 500");
            }

            Console.WriteLine("Text file written");
        }

        /// <summary>
        /// Writes values to a file in binary format using BinaryWriter.
        /// </summary>
        private void StreamReaderDemo(string filePath)
        {
            // StreamReader reads text from a file
            using (StreamReader reader = new StreamReader(filePath))
            {
                Console.WriteLine("\nReading Text:");

                string line;

                while ((line = reader.ReadLine()) != null)
                    Console.WriteLine(line);
            }

            using (StreamReader reader = new StreamReader(filePath))
            {
                // Read remaining complete text
                string text = reader.ReadToEnd();

                Console.WriteLine("\nReadToEnd:");
                Console.WriteLine(text);
            }
        }

        /// <summary>
        /// Writes values to a file in binary format using BinaryWriter.
        /// </summary>
        private void BinaryWriterDemo(string filePath)
        {
            // BinaryWriter writes values in binary format
            using (BinaryWriter writer = new BinaryWriter(File.Open(filePath, FileMode.Create)))
            {
                writer.Write(101);
                writer.Write("Travel");
                writer.Write(500.50);
                writer.Write(true);
            }

            Console.WriteLine("\nBinary data written");
        }

        /// <summary>
        /// Reads values from a binary file using BinaryReader.
        /// </summary>
        private void BinaryReaderDemo(string filePath)
        {
            // BinaryReader reads values from binary data
            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            {
                int expenseId = reader.ReadInt32();
                string category = reader.ReadString();
                double amount = reader.ReadDouble();
                bool approved = reader.ReadBoolean();

                Console.WriteLine("\nBinary Data:");
                Console.WriteLine("ExpenseId: " + expenseId);
                Console.WriteLine("Category: " + category);
                Console.WriteLine("Amount: " + amount);
                Console.WriteLine("Approved: " + approved);
            }
        }
    }
}