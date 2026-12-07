using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 3: INVESTIGATE   Inserting and Removing Items

            List<string> colors = new List<string> { "Red", "Green", "Blue" };

            // TODO: Insert "Yellow" at the second position using the method .Insert(index,value)
            colors.Insert(1, "Yellow");

            foreach (string color in colors) 
                {Console.WriteLine(color);}

            // TODO: Remove "Green" from the list using the method .Remove(value)
            colors.Remove("Green");

            foreach (string color in colors) 
                {Console.WriteLine(color);}

            

            Console.ReadKey();


        }
    }
}
