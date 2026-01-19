using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SeventhMedalion //still have to perfect the game and than add all the gold neccesaties
    {
        public void start()
        {
            bool skip = false;
            Console.WriteLine("7: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                

                bool playAgain = false;

                while (!playAgain)
                {
                    int player1Points = 0;
                    int player2Points = 0;

                    int one1 = 0;
                    int two1 = 0;
                    int three1 = 0;
                    int four1 = 0;
                    int five1 = 0;
                    int six1 = 0;

                    int one2 = 0;
                    int two2 = 0;
                    int three2 = 0;
                    int four2 = 0;
                    int five2 = 0;
                    int six2 = 0;

                    Console.WriteLine("how many rounds for the dice game?");
                    bool ammountCheck = float.TryParse(Console.ReadLine(), out float ammountRounds);
                    ammountRounds--;
                    int roundsCompleted = 0;
                    bool endGame = false;

                string percentage1 = " ";
                string percentage2 = " ";

                 //   bool roundCheck = ammountRounds(Math.Round);

                while (!ammountCheck || ammountRounds < 1)
                {
                    Console.WriteLine("numbers are required and have to be higher than 1");
                    ammountCheck = float.TryParse(Console.ReadLine(), out ammountRounds);
                    ammountRounds--;
                }
                Random randomGen = new Random();
               
                
                
                    Console.WriteLine("The dice game BEGINS!!!");
                    while (!endGame)
                    {

                        if (ammountRounds == roundsCompleted)
                        {
                            endGame = true;
                            //point in % still refuse to work
                            
                            
                        }
                        Console.WriteLine("throw the dice!");



                        roundsCompleted++;
                        int player1Dice = randomGen.Next(7);
                        int player2Dice = randomGen.Next(7);

                        if (player1Dice == 0)
                        {
                            player1Dice = 1;
                        }
                        if (player2Dice == 0)
                        {
                            player2Dice = 1;
                        }
                        Console.ReadLine();
                        Console.WriteLine($"player 1 has thrown a {player1Dice}.");

                        Console.ReadLine();
                        Console.WriteLine($"player 2 has thrown a {player2Dice}.");

                        if (player1Dice == 1)
                        {
                            one1++;
                        }
                        if (player1Dice == 2)
                        {
                            two1++;
                        }
                        if (player1Dice == 3)
                        {
                            three1++;
                        }
                        if (player1Dice == 4)
                        {
                            four1++;
                        }
                        if (player1Dice == 5)
                        {
                            five1++;
                        }
                        if (player1Dice == 6)
                        {
                            six1++;
                        }

                        if (player2Dice == 1)
                        {
                            one2++;
                        }
                        if (player2Dice == 2)
                        {
                            two2++;
                        }
                        if (player2Dice == 3)
                        {
                            three2++;
                        }
                        if (player2Dice == 4)
                        {
                            four2++;
                        }
                        if (player2Dice == 5)
                        {
                            five2++;
                        }
                        if (player2Dice == 6)
                        {
                            six2++;
                        }

                        if (player1Dice > player2Dice)
                        {

                            player1Points++;
                            Console.WriteLine(" ");
                            Console.WriteLine($"player 1 has {player1Points} points!");
                        }
                        if (player2Dice > player1Dice)
                        {
                            player2Points++;
                            Console.WriteLine(" ");
                            Console.WriteLine($"player 2 has {player2Points} points!");
                        }

                    }
                    ammountRounds++;
                    percentage1 = "player 1 achieved a " + ((player1Points / ammountRounds) * 100 + "% of rounds won.");
                    percentage2 = "player 2 achieved a " + ((player2Points / ammountRounds) * 100 + "% of rounds won.");

                    string score = $"player 1 has {player1Points} points and player 2 has {player2Points} points!";
                    string statsPlayer1 = $"Player 1 has rolled" +
                        $" {one1} ones, {two1} twos, {three1} threes, {four1} fours, {five1} fives and {six1} sixes";
                    string statsPlayer2 = $"Player 2 has rolled" +
                       $" {one2} ones, {two2} twos, {three2} threes, {four2} fours, {five2} fives and {six2} sixes";
                    Console.WriteLine("");
                    if (player1Points > player2Points)
                    {
                        Console.WriteLine("Player 1 has won!");
                    }
                    if (player1Points < player2Points)
                    {
                        Console.WriteLine("Player 2 has won!");
                    }
                    if (player1Points == player2Points)
                    {
                        Console.WriteLine("it's a tie!");
                    }
                    Console.WriteLine(score);


                    Console.WriteLine(percentage1);
                    Console.WriteLine(statsPlayer1);

                    Console.WriteLine(percentage2);
                    Console.WriteLine(statsPlayer2);

                    Console.ReadLine();
                    Console.Clear();

                    Console.WriteLine("Would you like to play again? y/n");
                    string retry = Console.ReadLine();
                    if(retry == "n")
                    {
                        playAgain = true;
                    }
                    Console.Clear();

                } //make scoresystem and the stats of how many eyes there ahs been thrown the most and the stats of the other ones

            }
        }
    }
}

