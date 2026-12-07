using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_8
{
    internal class Program
    {//Task 8: INVESTIGATE   Using Parameters and their Scope
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the original price:");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter the discount rate (as a decimal):");
            double discountRate = Convert.ToDouble(Console.ReadLine());

            ApplyDiscount(price, discountRate);

            Console.WriteLine("The value of Price back in main is: " + price);

        }

        static void ApplyDiscount(double price, double discountRate)
        {
            // Complete this procedure to calculate and display the discounted price

        }
    }
}
