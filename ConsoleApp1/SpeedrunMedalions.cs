using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SpeedrunMedalions
    {




        //medal 1 is already complete by applicantlist

        public void medalionTwo()
        {
            bool skip = false;
            Console.WriteLine("2: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                bool repeat = true;
                while (repeat) { 

                Console.WriteLine("There is fork in the path wich way will you go? left, right or forward");
                string lesserRoomChoise = Console.ReadLine();

                if (lesserRoomChoise == "left")
                {
                    Console.WriteLine("You entered a cave with a bear in it!" +
                        " you have now become friends with the bear");
                }
                else
                {
                    if (lesserRoomChoise == "forward")
                    {
                            Console.WriteLine("You walk forwards on the path but suddenly got " +
                                "grabbed by a... SKUNK?!?!?!?");
                            Console.WriteLine("HOW DOES THAT MAKE ANY SENCE... oh yea" +
                            " you got gassed to death, doomed to stink for a decade at the very minimum");
                    }
                    else
                        if (lesserRoomChoise == "right")
                    {
                            Console.WriteLine("You have chosen the RIGHT path ehehhe yea, funny word play ");
                            Console.WriteLine("but ehhh you walk across the street and an icecream truck drove you over, you died but hey " +
                            "you can finally say you were a COOL person in the afterlife");

                    }
                    else
                    {
                        Console.WriteLine("You... went BACKWARDS!?!?!? That wasn't even an option! ");
                        Console.WriteLine("welp, as you walk backwards you suddenly stumble on a rock and oh no, " +
                            "you hit your head and got braindamage... not that anything chanced though.");
                    } //this is bronze so worth 1 point

                }
                Console.WriteLine("");
                Console.WriteLine("Do you wish to go again? y/n");

                    string retry = Console.ReadLine();
                    Console.Clear();
                if(retry == "n")
                    {
                        repeat = false;
                    }
            }

            }
        }
        public void medalionThree()
        {

            bool skip = false;
            Console.WriteLine("3: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                Console.WriteLine("What kind of weather do we have today?");

                bool weatherWhile = false;
                string weather = "something";
                while (!weatherWhile)
                {
                    Console.WriteLine("Is it A: snowy, B: sunny or C: rainy");
                    weather = Console.ReadLine();
                    if (weather == "A" || weather == "B" || weather == "C")
                    {
                        weatherWhile = true;
                    }



                }

                Console.WriteLine("What is the temperature?");

                bool intCheck = int.TryParse(Console.ReadLine(), out int temp);

                //local string so it's nice and neat!
                //int.TryParse allowes one to converd the string you make with readline into an int
                //and it has a boolean to show if it succeeded and the out is there to ind of show its final value


                while (!intCheck)
                {
                    Console.WriteLine("the temperature has to be a number.");
                    intCheck = int.TryParse(Console.ReadLine(), out temp);
                }

                if (weather == "A" && temp <= 0)
                {
                    Console.WriteLine("It's a snowy day today! Better put on a your gloves because it's" +
                        " time to play with the snow!");

                }
                if (weather == "A" && temp > 0)
                {
                    Console.WriteLine("Sadly enough this snow won't last long...");
                }

                if (weather == "B" && temp >= 20)
                {
                    Console.WriteLine("This is a sunny day PERFECT for a dive in the pool.");
                }
                if(weather == "B" && temp < 20)
                {
                    Console.WriteLine("It sure is cold today even though the sun is shining so bright!");
                }

                if (weather == "C" && temp < 20)
                {
                    Console.WriteLine("It's a great day for the trees today, they can FINNALY take a shower " +
                        "again! Oh yea, it's best if you take an umbrella with you today. xD");
                }
                if (weather == "C" && temp > 20)
                {
                    Console.WriteLine("The rain goes quite nice with all this hot weather!");
                }

            }
        }

        public void medalionFour()
        { //might be good to do some more work on this one to get to know the mechanics more
            bool skip = false;
            Console.WriteLine("4: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                DateTime currentDate = DateTime.Now;

                int day = currentDate.Day;
                int month = currentDate.Month;
                int year = currentDate.Year;

                Console.WriteLine("Enter the day you were born");
                bool intCheckDay = int.TryParse(Console.ReadLine(), out int birthDay);
                Console.WriteLine("Enter the month you were born");
                bool intCheckMonth = int.TryParse(Console.ReadLine(), out int birthMonth);
                Console.WriteLine("Enter the year you were born in");
                bool intCheckYear = int.TryParse(Console.ReadLine(), out int birthYear);

                while (!intCheckDay)
                {
                    Console.WriteLine("It has to be a number");
                    intCheckDay = int.TryParse(Console.ReadLine(), out birthDay);
                }
                while (!intCheckMonth)
                {
                    Console.WriteLine("It has to be a number");
                    intCheckMonth = int.TryParse(Console.ReadLine(), out birthMonth);
                }
                while (!intCheckYear)
                {
                    Console.WriteLine("It has to be a number");
                    intCheckYear = int.TryParse(Console.ReadLine(), out birthYear);

                }

                DateTime actualBirthday = new DateTime(birthYear, birthMonth, birthDay);
                int yourAge = currentDate.Year - actualBirthday.Year;

                Console.Clear();
                if (actualBirthday > currentDate.AddYears(-yourAge))
                {
                    yourAge--;
                    Console.WriteLine($"You're {yourAge} years old.");
                }

                if (yourAge >= 18)
                {
                    Console.WriteLine("You can now vote.");
                }

                if (yourAge >= 18)
                {
                    Console.WriteLine("You can drink liquor legally now.");
                }
                if (yourAge >= 50)
                {
                    Console.WriteLine("You have already gone through your mid-life crisis!!!");
                }
                if (yourAge >= 80)
                {
                    Console.WriteLine("You most definitely got your pension now.");
                }

            }
        }


        public void medalionFive()
        {
            bool skip = false;
            Console.WriteLine("5: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                //make a while loop so you can't make a mistake and make an ammount variable
                Console.WriteLine("You are makking a math questions, when do the questions stop?");
                bool ammountCheck = int.TryParse(Console.ReadLine(), out int ammount);

                while (!ammountCheck)
                {
                    Console.WriteLine("It has to be a number");
                    ammountCheck = int.TryParse(Console.ReadLine(), out ammount);
                }
                Console.WriteLine("Where do you want to start? Remember this has to be kept below the ammount of questions");
                bool iCheck = int.TryParse(Console.ReadLine(), out int start);
                while (!iCheck)
                {
                    Console.WriteLine("It has to be a number");
                    iCheck = int.TryParse(Console.ReadLine(), out start);

                }


                ammount += 1;

                Console.WriteLine("What table do you want for the multiplication?");
                bool multiplicationCheck = int.TryParse(Console.ReadLine(), out int multiplication);

                while (!multiplicationCheck)
                {
                    Console.WriteLine("It has to be a number");
                    multiplicationCheck = int.TryParse(Console.ReadLine(), out multiplication);
                }

                Console.WriteLine(" ");
                for (int i = start; i < ammount; i++)
                {
                    Console.WriteLine(i * multiplication);
                }


            }
        }
    }
}
