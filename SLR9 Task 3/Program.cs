using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 3: INVESTIGATE   Reading a Line from a Text File

            //get file name and path
            string path = Directory.GetCurrentDirectory();
            //Step 1: complete the following to concatonate the filename to the directory path
            string filePath = path + @"\data.txt";

            // Use StreamReader to read and display a line of text from a text file

            //Step 2: complete the following to open a file to read data from using SteamReader
            StreamReader textFile = new StreamReader(filePath);
            //Step 3: complete the following to read a string from the file and store in a string variable called Line
            string Line = textFile.ReadLine();

            Console.WriteLine("First line: " + Line);
            textFile.Close(); //close file
        }
    }
}
