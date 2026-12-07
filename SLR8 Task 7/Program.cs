using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_7
{
    internal class Program
    {//Task 7: INVESTIGATE   Using Parameters
        static void Main(string[] args)
        {
            int result = 0;
            int Num1, Num2;
            //get two numbers input
            Console.Write("Enter first number: ");
            Num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            Num2 = Convert.ToInt32(Console.ReadLine());
            //get user to choose what operation to carry out
            string choice = getChoice();
            switch (choice)
            {
                case "A":
                    result = addNumber(Num1, Num2);
                    break;
                case "B":
                    result = subtractNumber(Num1, Num2);
                    break;
                case "C":
                    result = divideNumber(Num1, Num2);
                    break;
                case "D":
                    result = multiplyNumber(Num1, Num2);
                    break;
                default:
                    Console.WriteLine("Incorrect choice");
                    break;
            }
            //output the result
            if (result != 0) { Console.WriteLine(result); }
        }

        static int addNumber(int Num1, int Num2)
        {//function to add 2 numbers together and return the result

            Console.WriteLine("You chose Addition");
            return (Num1 + Num2);
        }

        static int subtractNumber(int Num1, int Num2)
        {//function to subtract 2 numbers and return the result

            Console.WriteLine("You chose Subtraction");
            return (Num1 - Num2);
        }


        //create function to divide num1/num2 and return the result


        static int divideNumber(int Num1, int Num2)
        {//function to divide 2 numbers and return the result

            Console.WriteLine("You chose Division");
            return (Num1 / Num2);
        }



        //create function to multiple num1 * num2 and return the result

        static int multiplyNumber(int Num1, int Num2)
        {//function to multiply 2 numbers and return the result

            Console.WriteLine("You chose Multiplication");
            return (Num1 * Num2);
        }


        static string getChoice()
        {//get user to choose what operation to carry out
            Console.WriteLine("Do you want add (A) or subtract (S)");
            Console.WriteLine("A: Add numbers together");
            Console.WriteLine("B: Subtract numbers");
            Console.WriteLine("C: Divide numbers");
            Console.WriteLine("D: Multiply numbers");
            Console.Write("\nEnter Choice: ");
            return Console.ReadLine().ToUpper();
        }
    }
}
