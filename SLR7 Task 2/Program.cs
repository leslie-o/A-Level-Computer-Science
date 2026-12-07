using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 2: INVESTIGATE   Creating a Populated List and Iterating
            
            //create a populated List of integers with values from 1 to 5
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // TODO: Use a for loop to print each number in the list
            for (int i = 1; i<=numbers.Count; i++)
            { Console.WriteLine(i); }



            Console.WriteLine("Now time for the foreach loop: ");
            // TODO: Use a foreach loop to print each number in the list again

            foreach (int number in numbers)
            { Console.WriteLine(number); }



            Console.ReadKey();

        }
    }
}
