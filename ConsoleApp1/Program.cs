using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter your name and age, please do use numbers for your age, not doing so will result in failure.");
            string inputName = Console.ReadLine();
            Console.WriteLine(inputName);
            string inputAge = Console.ReadLine();
            Console.WriteLine(inputAge);



            if (inputAge.All(char.IsDigit))
            {
                Console.WriteLine("Aplicant " + inputName + ", age " + inputAge + " you can proceed with the next trial so please do, come closer.");
            }
            else
            {
                Console.WriteLine("Sadly, " + inputName + "'s" + " intelligence was lackluster so we'll have the next applicant come over.");
                    Console.WriteLine("And we'll have you, " + inputName +" restart the program in order to shame you.");
            }
               //ask how i can possibly chance it so that it can be retried
            
            }
        }
    }


