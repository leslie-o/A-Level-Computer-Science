using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 1: INVESTIGATE   Writing to a Text File

            //get file name and path
            string path = Directory.GetCurrentDirectory();
            string fileName = path + @"\output.txt";

            // Step 1: Complete the following to open a file to write to
            StreamWriter textFile = new StreamWriter(fileName);
            
            //Step 2: complete the following to write the string "Hello World" to the file
            textFile.WriteLine("Hello World ");
            
            textFile.Close(); //close file

            Console.WriteLine("Data written to " + fileName);
        }
    }
}
