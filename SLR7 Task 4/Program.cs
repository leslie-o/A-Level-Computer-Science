using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 4: INVESTIGATE   Using List Methods - .IndexOf and .Contains

            List<string> cities = new List<string> { "London", "New York", "Tokyo", "Paris" };
            // TODO: Check if "Tokyo" is in the list and print its index
            if (cities.Contains("Tokyo"))
            {
                Console.WriteLine("Tokyo is at index: " + cities.IndexOf("Tokyo"));
            }

            // TODO: If "Berlin" is not in the list, add it
            if (!cities.Contains("Berlin"))
            {
                cities.Add("Berlin");
            }

            //print the entire list
            foreach (string city in cities) 
            {Console.WriteLine(city);}



            Console.ReadKey();
        }
    }
}
