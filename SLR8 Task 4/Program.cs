using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_4
{
    internal class Program
    {//Task 4: INVESTIGATE Creating and Using a Function

        static void Main(string[] args)
        {
            int addResult = addNumber();
            Console.WriteLine(addResult);
            //call your function to subtract two numbers and store the result in a variable called subtractResult
            int subtractResult = subtractNumber();
            Console.WriteLine(subtractResult);
        }

        static int addNumber()
        {//function to add 2 numbers together and return the result
            
            Console.Write("Enter first number: ");
            int Num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int Num2 = Convert.ToInt32(Console.ReadLine());
            return (Num1 + Num2);
        }

        //Create function here called subtractNumber() that subtracts two numbers and returns the result

        static int subtractNumber()
        {

            Console.Write("Enter first number: ");
            int Num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int Num2 = Convert.ToInt32(Console.ReadLine());
            return (Num1 - Num2);
        }
    }
}
