using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SLR7_Task_14
{
    internal class Program
    {
        struct Player
        {//definition of the player record structure
            public string playerName;
            public int totalScore;
        }
        static void Main(string[] args)
        {//Task 14: TRY: Player Scores (Exam Question)

            /*A games company has developed a game called Kidz Arrowz.
            The players throw an arrow at a target board and are awarded different points depending on which circle the arrow lands.

            This program is used to keep track of the scores for each competition.
            The user will enter the number of players, and the name of each player, in that competition to a maximum of 10.
            The program will then ask for the score of each player in turn.
            Each competition has 8 rounds, with each player throwing one arrow each round.The program will then display the total score of each player.*/

            Player[] scores = new Player[10];  //players are stored in array called scores

            //allow the user to input the number of players(no more than 10)
            int numberOfPlayers = 0;
            /*Type code here that repeatedly asks for the number of players until the user inputs a value less than or equal to 10*/

            //allow the user to input and store the name of each player
            for (int i = 0; i < scores.Length; i++) 
            { 
                /*Enter code here to prompt for the name of each player and store in the array*/
            }

            //For each round:
            for (int round = 1; round <= 8; round++)
            {
                //output the round number at the start of a round
                Console.WriteLine(/*Type code here */);

                //Enter code here to do the following for each player:
                    //display the player number for the score that needs to be entered
                    //allow the user to input the score for each player
                    //add the score to the players total
            }

            //Enter code her to doe the following for each player:
                //Output the total score of each player with their name e.g.Johnny scored 3
                //the average(mean) score of each player over the 8 rounds, with their name e.g.If Johnny’s total score is 38, then Johnny’s average is 4.75.

        }
    }
}
