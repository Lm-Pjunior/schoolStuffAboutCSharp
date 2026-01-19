using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp1
{
    public class ApplicantList
    {
        private string _name;
        private string _age;
        private bool _repeat = true;
        //private bool _newApplicant = false;

        public ApplicantList(string name, string age)
        {

            _name = name;
            _age = age;
            
            //age = Console.ReadLine(); find the int version of readline
            Console.WriteLine($"Test applicantlist {_name}, {_age}");

            
        }
        // ApplicantList<T> this is the wrong thing


        /*
    if you want to use an array, you can do that with Record[] myArray = new Record[3];
        myArray[0] = new Record("first", "last", "e-mail");
        List<T>
        List<Record> list = new List<Record>()
        uses an array to store items which is expanded when the list reaches its capacity,
        e.g.: List<Record> myList = new List<Record>(); myList.Add(new Record("first", "last", "e-mail"));
        */

        public bool addMoreApplicants(bool addAplicant)
        {

            return addAplicant = true;
        }

        public bool playerDesignation(bool makePlayer)
        {
            return makePlayer = true;

        }

    
        public void Applicants()
        {
            
            //bug: if you place an enter as age it see it as a number has been filled
            while (_repeat) {
                
                if (_age.All(char.IsDigit))
                {
                    Console.WriteLine($"Recruiter: Applicant {_name}, age {_age}, you have " +
                        $"succesfully passed... and have been promoted to recruit.");
                        
                        Console.WriteLine($"we will begin a new test shortly. " +
                            $"So please do, come closer.");
                    _repeat = false;
                    playerDesignation(true);
                }
                else 
                {
                    Console.Clear();
                    Console.WriteLine($"Recruiter: " +
                        $"Applicant {_name} has not only failed this test " +
                        $"or our expectation" +
                        $" with his lackluster intelligence");
                        Console.WriteLine($" but also the people so he will be temporarely" +
                        $" send to the shelter after he introduces the next applicant.");

                    Console.WriteLine(" ");
                    Console.WriteLine($"{_name}: Uhhhh, please come ovwer apiclante?");
                    Console.WriteLine(" ");
                    Console.WriteLine("Recruiter: Was even THAT too much to ask for?!?" +
                        " How hopeless can one be!");


                    //do the add list thingy here or in the main program bit
                    //_newApplicant = true;

                    
                    
                    Console.Write("System: Please enter your name here: ");
                   _name = Console.ReadLine();

                    Console.WriteLine("System: Please enter your age but beware " +
                        "only use number because failing to comply means failure.");
                    Console.WriteLine(" ");

                    Console.Write("Please enter your age here: ");
                    _age = Console.ReadLine();


                    addMoreApplicants(true);
                    //if playerDesignation { applicantList.Add basicly whut i have to do next!

                }




            }
            Console.WriteLine("Press enter to continue");
            Console.ReadLine();
            Console.Clear();

        }



        }//make an list
     //for the list i need it to go like this (list name).Last to pick out the alst name for the mc!
    }

