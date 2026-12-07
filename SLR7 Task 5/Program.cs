using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 5: TRY   Check and Print List Details

            //create a populated list of exam scores
            List<int> scores = new List<int> { 60, 75, 90, 82 };

            // TODO: Use a while loop to check if any score is below 70 and print a message if so
            bool improvementNeeded = false;
            int index = 0;
            while (!improvementNeeded && index < scores.Count)
            {//check each value in the list to see if they are below 70
                foreach (int score in scores)
                {
                    if (score < 70)
                    {
                        Console.WriteLine("some students need improvement");
                    }
                }
            }
                

            // TODO: Use a loop to print each score with the format "Score: " + score

            foreach (int score in scores)
            {
                {
                    Console.WriteLine("Score: " + score);
                }
            }
        }
    }
}
