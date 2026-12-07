using System;
using System.IO;

namespace ExpenseManagement.Advanced.FileSystem
{
    public class FileBasics
    {
        public void Run()
        {
            string dataDirectory = Path.Combine("C:\\Users\\hardik.h\\source\\repos\\ExpenseManagement\\ExpenseManagement", "File");
            Directory.CreateDirectory(dataDirectory);

            string filePath = Path.Combine(dataDirectory, "Expenses.txt");

            Console.WriteLine("Directory Exists: " + Directory.Exists(dataDirectory));

            // Create empty file
            if (!File.Exists(filePath))
                File.Create(filePath).Dispose(); // dispose() just close the stream used to access the and release whatever stream holding

            Console.WriteLine("File Exists: " + File.Exists(filePath));

            // Write text
            File.WriteAllText(filePath, "ExpenseId: 101, Category: Travel, Amount: 500");

            // Write multiple lines
            File.WriteAllLines(filePath, new[]
            {
                "ExpenseId: 101, Category: Travel, Amount: 500",
                "ExpenseId: 102, Category: Food, Amount: 300"
            });

            // Read complete text
            Console.WriteLine("\nReadAllText:");
            Console.WriteLine(File.ReadAllText(filePath));

            // Read lines separately
            Console.WriteLine("\nReadAllLines:");
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
                Console.WriteLine(line);

            // Append text
            File.AppendAllText(filePath, Environment.NewLine + "ExpenseId: 103, Category: Hotel, Amount: 1500");

            // Append multiple lines
            File.AppendAllLines(filePath, new[]
            {
                "ExpenseId: 104, Category: Food, Amount: 700",
                "ExpenseId: 105, Category: Travel, Amount: 1200"
            });

            // Read binary data
            byte[] bytes = File.ReadAllBytes(filePath);
            Console.WriteLine("\nFile Size: " + bytes.Length + " bytes");

            // Copy file
            string copiedFilePath = Path.Combine(dataDirectory, "ExpensesCopy.txt");
            File.Copy(filePath, copiedFilePath, true);

            // Move file
            string movedFilePath = Path.Combine(dataDirectory, "MovedExpenses.txt");
            File.Move(copiedFilePath, movedFilePath, true);

            // Get file attributes
            FileAttributes attributes = File.GetAttributes(filePath);
            Console.WriteLine("\nFile Attributes: " + attributes);

            // Get file dates
            Console.WriteLine("Created: " + File.GetCreationTime(filePath));
            Console.WriteLine("Last Access: " + File.GetLastAccessTime(filePath));
            Console.WriteLine("Last Write: " + File.GetLastWriteTime(filePath));

            // Get files
            Console.WriteLine("\nFiles:");
            foreach (string file in Directory.GetFiles(dataDirectory))
                Console.WriteLine(file);

            // Get directories
            Console.WriteLine("\nDirectories:");
            foreach (string directory in Directory.GetDirectories("C:\\Users\\hardik.h\\source\\repos\\ExpenseManagement\\ExpenseManagement"))
                Console.WriteLine(directory);

            // Get files and directories together
            Console.WriteLine("\nFile System Entries:");
            foreach (string entry in Directory.GetFileSystemEntries(dataDirectory))
                Console.WriteLine(entry);

            // Delete file
            File.Delete(movedFilePath);

            Console.WriteLine("\nMoved File Exists: " + File.Exists(movedFilePath));

            // Delete directory
            string temporaryDirectory = Path.Combine("Data", "Temporary");
            Directory.CreateDirectory(temporaryDirectory);
            Directory.Delete(temporaryDirectory);

            Console.WriteLine("Temporary Directory Exists: " + Directory.Exists(temporaryDirectory));
        }
    }
}