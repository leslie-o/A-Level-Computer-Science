using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CH_5_Tanks_problem_revisited
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] Board = new string[8, 8]; // 8x8 board
            // place CPU tanks on the board
            int X = 0, Y = 0;
            Random Number = new Random();
            // Place 10 tanks
            for (int Tank = 0; Tank < 10; Tank++)
            {
                bool ValidSpawn = false;
                // Two tanks cannot occupy the same square
                while (!ValidSpawn)
                {
                    X = Number.Next(0, 8);
                    Y = Number.Next(0, 8);
                    if (Board[X, Y] != "Tank")
                    {
                        ValidSpawn = true;
                    }
                }
                // Spawn the tank
                Board[X, Y] = "Tank";
                Console.WriteLine(X + " " + Y);
            }

            //play the game
            Console.WriteLine("10 tanks are incomming. You have 30 shells to destroy them!");
            int Score = 0;
            int Shells = 30;
            // Play until the game is won or there are no shells left
            while (Score < 10 && Shells > 0)
            {
                Shells--;


                //get fire locations
                Console.Write("Enter X coordinate: ");
                X = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter Y coordinate: ");
                Y = Convert.ToInt32(Console.ReadLine());


                //check if square contains a tank it is a hit
                Boolean hit;
                if (Board[X, Y] == "Tank")
                { hit = true; }
                else
                { hit = false; }

                // If the shot was a hit increase the score
                if (hit)
                {
                    Score++;
                    Console.WriteLine("That's a hit! You have now scored {0}.", Score);
                }
                else
                {
                    Console.WriteLine("Miss. Only {0} shells left.", Shells);
                }
            }
            // If the player has scored 10 they have won
            if (Score == 10)
            {
                Console.WriteLine("All tanks have been destroyed.You WIN.");
            }
            else
            {
                Console.WriteLine("You are out of shells. You lose. Your score is {0}.", Score);
            }

        }
    }
}
