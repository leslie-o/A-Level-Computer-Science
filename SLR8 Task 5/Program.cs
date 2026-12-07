using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_5
{
    internal class Program
    {//Task 5: INVESTIGATE   Scope of Variables (Global)

        //correct program by declaring a global variable
        
        static void IncreaseCounter()
        {
            int increment = 5;
            Counter += increment; // <-- Why was* this generating an error?
        }

        public static int Counter;

        static void Main(string[] args)
        {
            Counter = 0;
            IncreaseCounter();
            Console.WriteLine("Counter: " + Counter);
        }
    }
}
