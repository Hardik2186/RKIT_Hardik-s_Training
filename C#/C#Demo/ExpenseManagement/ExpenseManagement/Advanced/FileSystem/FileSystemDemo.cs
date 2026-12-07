using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Advanced.FileSystem
{
    internal class FileSystemDemo
    {
        /// <summary>
        /// Runs the selected file system demonstrations.
        /// </summary>
        public void Run()
        {
            //FileBasicsDemo();
            //FileInfoDirectoryInfoDemo();
            FileStreamDemo();
            //FileReadersWriters();
        }

        /// <summary>
        /// Runs the basic file operations demonstration.
        /// </summary>
        private void FileBasicsDemo()
        {
            FileBasics fileBasicsDemo = new FileBasics();
            fileBasicsDemo.Run();
        }

        /// <summary>
        /// Runs the FileInfo and DirectoryInfo demonstration.
        /// </summary>
        private void FileInfoDirectoryInfoDemo()
        {
            FileInfoDirectoryInfo fileInfoDirectoryInfo = new FileInfoDirectoryInfo();
            fileInfoDirectoryInfo.Run();
        }

        /// <summary>
        /// Runs the FileStream demonstration.
        /// </summary>
        private void FileStreamDemo()
        {
            FileStreams fileStream = new FileStreams();
            fileStream.Run();
        }

        /// <summary>
        /// Runs the StreamReader, StreamWriter, BinaryReader, and BinaryWriter demonstration.
        /// </summary>
        private void FileReadersWriters()
        {
            FileReadersWriters fileReadersWriters = new FileReadersWriters();
            fileReadersWriters.Run();
        }    
    }
}
