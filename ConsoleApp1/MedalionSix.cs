using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class MedalionSix
    {
        public void medalSix()
        {
            bool skip = false;
            Console.WriteLine("6: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                Console.WriteLine("Guess a number! :D");
                int guesses = 0;

                Random randomNumberGen = new Random();
                int theNumber = randomNumberGen.Next(10001);
                bool correctGuess = false;

                while (!correctGuess)
                {
                    bool guessCheck = int.TryParse(Console.ReadLine(), out int guessNumber);
                    while (!guessCheck)
                    {
                        Console.WriteLine("it has to be a number if you hadn't NOTICED YET!!!!");
                        guessCheck = int.TryParse(Console.ReadLine(), out guessNumber);
                    }

                    if (guessNumber == theNumber)
                    {
                        Console.WriteLine($" correct! the number was {theNumber} and you guessed it in {guesses} guesses!");
                        correctGuess = true;
                    }
                    if (guessNumber > theNumber)
                    {
                        Console.WriteLine("That's too high, what are you thinking!?!? Go again!");
                        guesses++;
                    }
                    else
                    {
                        Console.WriteLine("what are you? shy? go big or GO HOME! Again!");
                        guesses++;

                    }
                }
            }

        }
    }
}
