using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_2
{
    internal class Program
    {//Task 2: INVESTIGATE   Creating and Using a Procedure

        static void Main(string[] args)
        {
            addNumber();
            //call your procedure to subract two numbers
            subtractNumber();
        }

        static void addNumber()
        {//procedure to add two numbers together and display the result
            Console.Write("Enter first number: ");
            int Num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int Num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Num1 + Num2);
        }

        //create a procedure here called subtractNumber() that subtracts two numbers and displays the result
        static void subtractNumber()
        {
            Console.Write("Enter first number: ");
            int Num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int Num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Num1 - Num2);
        
    }
    }
}
