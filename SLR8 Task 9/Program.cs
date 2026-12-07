using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR8_Task_9
{
    internal class Program
    {//Task 9: INVESTIGATE   Passing Parameters By Ref vs By Val


        static void Main(string[] args)
        {
            int score = 50;
            Console.WriteLine("Score before by-value method: " + score);
            AddBonusByValue(score);
            Console.WriteLine("Score after by-value method: " + score);

            Console.WriteLine("Score before by-ref method: " + score);
            AddBonusByRef(ref score);
            Console.WriteLine("Score after by-ref method: " + score);
        }

        static void AddBonusByValue(int score)
        {
            score += 10; // This change will not affect the original score in Main
            Console.WriteLine("Score inside by-value method: " + score);
        }

        static void AddBonusByRef(ref int score)
        {
            score += 10; // This change will affect the original score in Main
            Console.WriteLine("Score inside by-ref method: " + score);
        }
    }
}
