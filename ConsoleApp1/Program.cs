using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
//Do: ctrl, alt + L to open the solution explorer.
namespace ConsoleApp1
{
    //make it so it can use the failed applican names later on it has to be used in a for loop and the anmes shoukld be added
    //during the while loop!
    internal class Program
    {
        // private String age = Console.ReadLine();
        static void Main(string[] Args)
        {
            Console.WriteLine("Welcome to Facility Cs_z, please wait in" +
            " line and we will proceed shortly");

            Console.Write("System: Please enter your name here: ");
            string name = Console.ReadLine();

            Console.WriteLine("System: Please enter your age but beware " +
                       "only use number because failing to comply means failure");
            Console.WriteLine(" ");

            Console.Write("Please enter your age here: ");
            string age = Console.ReadLine();
            /*
           ApplicantList[] applicant = new ApplicantList[1];
            applicant[0] = new ApplicantList(name, age);
            applicant[0].Applicants();
            */

            //List<ApplicantList> = new List<ApplicantList>();




            // ApplicantList.playerDesignation = true;


            /*
    List<EmailData> lstemail = new List<EmailData>(); 
    lstemail.Add("JOhn","Smith","Los Angeles");
            */

            //  chooseRoom();  w h u t ? ? ?

            ApplicantList listStuff = new ApplicantList(name, age);
            listStuff.Applicants();

            

            SpeedrunMedalions runTheOpdr = new SpeedrunMedalions();
            MedalionSix medalSix = new MedalionSix();
            SeventhMedalion seventhMedal = new SeventhMedalion();
            MedalionEight player1 = new MedalionEight("John", 20, 5, 3);
            MedalionEight player2 = new MedalionEight("Kees", 80, 15, 1);
            MedalionNine weapon1 = new MedalionNine("The golden needle",10,"The golden needle, the pinacle of status only wielded by purest of heart");

            
                runTheOpdr.medalionTwo();
                Console.ReadLine();
                Console.Clear();

                runTheOpdr.medalionThree();
                Console.ReadLine();
                Console.Clear();

                runTheOpdr.medalionFour();
                Console.ReadLine();
                Console.Clear();

                runTheOpdr.medalionFive();
                Console.ReadLine();
                Console.Clear();

                medalSix.medalSix();
                Console.ReadLine();
                Console.Clear();
            
            seventhMedal.start();
                Console.ReadLine();
                Console.Clear();

                player1.showStats();
                Console.ReadLine();
                Console.Clear();

                weapon1.showStats();
                Console.ReadLine();
                Console.Clear();
            
        }
    }

    }

            
    
