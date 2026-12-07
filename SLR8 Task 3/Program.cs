using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_3
{
    internal class Program
    {//Task 3: INVESTIGATE   Calling a Function

        static void Main(string[] args)
        {
            // Call the function GetNumber and store the returned result in a variable called number
            int number = GetNumber();
            Console.WriteLine("The number is: " + number);
        }


        static int GetNumber()
        {// Function to return a number
            // Complete the function to return the number 42
            return (42);
        }
    }
}
