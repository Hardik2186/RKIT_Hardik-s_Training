using System;
using System.IO;
using System.Text;

namespace ExpenseManagement.Advanced.FileSystem
{
    public class FileStreams
    {
        /// <summary>
        /// Demonstrates FileStream operations including file modes, access permissions,
        /// file sharing, and seeking within a file.
        /// </summary>
        public void Run()
        {
            string dataDirectory = Path.Combine("Data", "FileSystem");
            Directory.CreateDirectory(dataDirectory);

            string filePath = Path.Combine(dataDirectory, "StreamExpenses.txt");

            BasicFileStream(filePath);
            FileModeDemo(filePath);
            FileAccessDemo(filePath);
            FileShareDemo(filePath);
            SeekDemo(filePath);
        }

        /// <summary>
        /// Demonstrates writing and reading data using FileStream and UTF-8 encoding.
        /// </summary>
        private void BasicFileStream(string filePath)
        {
            string text = "ExpenseId: 101, Category: Travel, Amount: 500";

            using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes(text); //it convert number,letter or else into digital binary number

                // Write bytes into the file
                stream.Write(data, 0, data.Length);

                // Push buffered data to the file
                stream.Flush();

                Console.WriteLine("Data Written");
                Console.WriteLine("Can Read: " + stream.CanRead);
                Console.WriteLine("Can Write: " + stream.CanWrite);
                Console.WriteLine("Can Seek: " + stream.CanSeek);
                Console.WriteLine("Length: " + stream.Length);
                Console.WriteLine("Position: " + stream.Position);
            }

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                byte[] data = new byte[stream.Length];

                // Read bytes from the file
                int bytesRead = stream.Read(data, 0, data.Length);

                string textRead = Encoding.UTF8.GetString(data, 0, bytesRead);

                Console.WriteLine("\nRead Data:");
                Console.WriteLine(textRead);
                Console.WriteLine("Bytes Read: " + bytesRead);
            }
        }

        /// <summary>
        /// Demonstrates different FileMode options for creating, opening, truncating, and appending files.
        /// </summary>
        private void FileModeDemo(string filePath)
        {
            Console.WriteLine("\nFILE MODE");

            // Create: Creates a new file or replaces existing content
            using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes("Create Mode");
                stream.Write(data, 0, data.Length);
            }

            // CreateNew: Creates only if the file does not already exist
            string createNewPath = Path.Combine(Path.GetDirectoryName(filePath), "CreateNew.txt");

            if (File.Exists(createNewPath))
                File.Delete(createNewPath);

            using (FileStream stream = new FileStream(createNewPath, FileMode.CreateNew, FileAccess.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes("CreateNew Mode");
                stream.Write(data, 0, data.Length);
            }

            // Open: Opens an existing file
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                Console.WriteLine("Open: " + stream.Length + " bytes");
            }

            // OpenOrCreate: Opens existing file or creates a new one
            string openOrCreatePath = Path.Combine(Path.GetDirectoryName(filePath), "OpenOrCreate.txt");

            using (FileStream stream = new FileStream(openOrCreatePath, FileMode.OpenOrCreate, FileAccess.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes("OpenOrCreate Mode");
                stream.Write(data, 0, data.Length);
            }

            // Truncate: Removes all existing content from a file
            using (FileStream stream = new FileStream(filePath, FileMode.Truncate, FileAccess.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes("Truncate Mode");
                stream.Write(data, 0, data.Length);
            }

            // Append: Writes new data at the end of the file
            using (FileStream stream = new FileStream(filePath, FileMode.Append, FileAccess.Write))
            {
                byte[] data = Encoding.UTF8.GetBytes("\nAppend Mode");
                stream.Write(data, 0, data.Length);
            }

            Console.WriteLine("FileMode examples completed");
        }

        /// <summary>
        /// Demonstrates different FileAccess options for controlling read and write permissions.
        /// </summary>
        private void FileAccessDemo(string filePath)
        {
            Console.WriteLine("\nFILE ACCESS");

            // Read: Stream can only read
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                Console.WriteLine("Read Access - CanRead: " + stream.CanRead);
                Console.WriteLine("Read Access - CanWrite: " + stream.CanWrite);
            }

            // Write: Stream can only write
            using (FileStream stream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write))
            {
                Console.WriteLine("Write Access - CanRead: " + stream.CanRead);
                Console.WriteLine("Write Access - CanWrite: " + stream.CanWrite);
            }

            // ReadWrite: Stream can read and write
            using (FileStream stream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {
                Console.WriteLine("ReadWrite Access - CanRead: " + stream.CanRead);
                Console.WriteLine("ReadWrite Access - CanWrite: " + stream.CanWrite);
            }
        }

        /// <summary>
        /// Demonstrates different FileShare options for controlling how other processes can access a file.
        /// </summary>
        private void FileShareDemo(string filePath)
        {
            Console.WriteLine("\nFILE SHARE");

            // None: Other processes cannot access the file while this stream is open
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                Console.WriteLine("FileShare.None");
            }

            // Read: Other processes can read the file
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                Console.WriteLine("FileShare.Read");
            }

            // Write: Other processes can write to the file
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Write))
            {
                Console.WriteLine("FileShare.Write");
            }

            // ReadWrite: Other processes can read and write
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                Console.WriteLine("FileShare.ReadWrite");
            }

            // Delete: Other processes can delete the file
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Delete))
            {
                Console.WriteLine("FileShare.Delete");
            }
        }

        /// <summary>
        /// Demonstrates moving the FileStream position and reading data from a specific position in a file.
        /// </summary>
        private void SeekDemo(string filePath)
        {
            Console.WriteLine("\nSEEK");

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                // Position tells where the next read/write will happen
                Console.WriteLine("Initial Position: " + stream.Position);

                // Move to the beginning of the file
                stream.Seek(0, SeekOrigin.Begin);

                Console.WriteLine("Begin Position: " + stream.Position);

                // Move 5 bytes from the beginning
                stream.Seek(5, SeekOrigin.Begin);

                Console.WriteLine("Position After Seek: " + stream.Position);

                byte[] data = new byte[10];

                // Read from the current position
                int bytesRead = stream.Read(data, 0, data.Length);

                string text = Encoding.UTF8.GetString(data, 0, bytesRead);

                Console.WriteLine("Data From Position:");
                Console.WriteLine(text);
            }
        }
    }
}