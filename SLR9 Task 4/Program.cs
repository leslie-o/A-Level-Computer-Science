using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 4: INVESTIGATE   Reading All Lines from a File

            //get file name and path
            //Step 1: Complete the following to get the directory and concatonate with the filename to create a path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\data.txt";

            // Use StreamReader to read and display all lines from a text file
            //Step 2: write the instruction to open a file to read data from using StreamReader
           StreamReader textFile = new StreamReader(filePath);

            string Line;
            while ((Line = textFile.ReadLine()) != null)//repeatedly read a line until it is blank
            {
                //Step 3: output the contents of the text read in
                Console.WriteLine(Line);
            }

            textFile.Close(); //close file
        }
    }
}
