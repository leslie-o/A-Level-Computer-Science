using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 2: INVESTIGATE   Appending to an Existing File

            //get file name and path
            //Step 1: complete the following to get the directory where the file should be stored
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\data.txt";

            // Use StreamWriter append a new line to the file
            //Step 2: complete the following to open a file to write to (Hint, you need to add ,true to append)
            StreamWriter textFile = new StreamWriter (filePath, true);

            //Step 3: complete the following to write the string "Appended Line." to the file
            textFile.WriteLine("Appended Line.");

            textFile.Close(); //close file

            Console.WriteLine("Data written to " + filePath);
        }
    }
}
