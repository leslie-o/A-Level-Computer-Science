using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 5: INVESTIGATE   Reading Values into an Array

            //get file name and path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\numbers.txt";

            // Use StreamReader to read and display all lines from a text file
            StreamReader textFile = new StreamReader(filePath);

            string Line; //create string value
            int[] numbers = new int[5]; //create empty array to store values
            int index = 0; //set initial index to 0

            //Step 1: complete the following condition to read a line from the file
            while ((Line = textFile.ReadLine() ) != null)//repeatedly read a line until it is blank
            {           //Step 2: complete the following to assign the line read in to the next index in the array
                numbers[index] = Convert.ToInt32(Line);
                index++;  //update the index
            }

            //Step 3: complete the following code to close the file
            textFile.Close();

            //output contents of array
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
