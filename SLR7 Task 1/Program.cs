using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 1: INVESTIGATE   Creating and Adding Items to an empty List

            //creates an empty list of data type String
            List<string> names = new List<string>();

            // TODO: Add three names to the list using the .Add method
            names.Add("damien");
            names.Add("momin");
            names.Add("leslie");


            //Iterate through the list and output each item
            Console.WriteLine("The names in the list are:");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.ReadKey();
        }

    }
}
