using System;
using System.IO;

namespace ExpenseManagement.Advanced.FileSystem
{
    public class FileInfoDirectoryInfo
    {
        /// <summary>
        /// Demonstrates file and directory management using FileInfo and DirectoryInfo,
        /// including file information, copy, move, directory operations, and deletion.
        /// </summary>
        public void Run()
        {
            string dataDirectory = Path.Combine(@"C:\Users\hardik.h\source\repos\ExpenseManagement\ExpenseManagement", "File");
            Directory.CreateDirectory(dataDirectory);

            string filePath = Path.Combine(dataDirectory, "ExpenseInfo.txt");

            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "ExpenseId: 101, Category: Travel, Amount: 500");

            FileInfo file = new FileInfo(filePath);

            Console.WriteLine("FILE INFO");

            // Basic file information
            Console.WriteLine("Name: " + file.Name);
            Console.WriteLine("Full Name: " + file.FullName);
            Console.WriteLine("Extension: " + file.Extension);
            Console.WriteLine("Directory Name: " + file.DirectoryName);
            Console.WriteLine("Exists: " + file.Exists);
            Console.WriteLine("Length: " + file.Length + " bytes");

            // File date information
            Console.WriteLine("Created: " + file.CreationTime);
            Console.WriteLine("Last Access: " + file.LastAccessTime);
            Console.WriteLine("Last Write: " + file.LastWriteTime);

            // File operations
            string copyPath = Path.Combine(dataDirectory, "ExpenseInfoCopy.txt");
            file.CopyTo(copyPath, true);

            string movePath = Path.Combine(dataDirectory, "ExpenseInfoMoved.txt");
            FileInfo movedFile = new FileInfo(copyPath);
            movedFile.MoveTo(movePath, true);

            Console.WriteLine("Copy and Move completed");

            Console.WriteLine("\nDIRECTORY INFO");

            DirectoryInfo directory = new DirectoryInfo(dataDirectory);

            // Basic directory information
            Console.WriteLine("Name: " + directory.Name);
            Console.WriteLine("Full Name: " + directory.FullName);
            Console.WriteLine("Exists: " + directory.Exists);
            Console.WriteLine("Parent: " + directory.Parent?.FullName);
            Console.WriteLine("Root: " + directory.Root.FullName);

            // Directory date information
            Console.WriteLine("Created: " + directory.CreationTime);
            Console.WriteLine("Last Access: " + directory.LastAccessTime);
            Console.WriteLine("Last Write: " + directory.LastWriteTime);

            // Get files inside directory
            Console.WriteLine("\nFiles:");
            FileInfo[] files = directory.GetFiles();

            foreach (FileInfo item in files)
                Console.WriteLine(item.Name);

            // Get directories inside directory
            Console.WriteLine("\nDirectories:");
            DirectoryInfo[] directories = directory.GetDirectories();

            foreach (DirectoryInfo item in directories)
                Console.WriteLine(item.Name);

            // Create subdirectory
            DirectoryInfo backupDirectory = new DirectoryInfo(
                Path.Combine(dataDirectory, "Backup"));

            if (!backupDirectory.Exists)
                backupDirectory.Create();

            Console.WriteLine("\nBackup Directory Created: " + backupDirectory.Exists);

            // Delete file
            FileInfo fileToDelete = new FileInfo(movePath);

            if (fileToDelete.Exists)
                fileToDelete.Delete();

            Console.WriteLine("Moved File Exists: " + fileToDelete.Exists);
            //directory supports moveto() but  not copyto()
        }
    }
}