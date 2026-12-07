using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_6
{
    internal class Program
    {//Task 6: INVESTIGATE   Scope of Variables (Global vs Local)

        static int totalSales = 1000; // Global variable
        static void Main(string[] args)
        {
            int dailySales = 200; // Local variable
            Console.WriteLine("Total sales before update: " + totalSales);
            Console.WriteLine("Daily sales before update: " + dailySales);

            UpdateSales(dailySales); //call procedure

            Console.WriteLine("Total sales after update: " + totalSales);
            Console.WriteLine("Daily sales after update: " + dailySales);
        }

        static void UpdateSales(int sales)
        {
            int dailySales = 100; // Local variable
            totalSales += sales; // Modifies the global variable
            dailySales += 50; // Modifies the local parameter only
            Console.WriteLine("Updated daily sales inside UpdateSales: " + dailySales);
        }
    }
}
