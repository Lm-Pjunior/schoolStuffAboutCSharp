using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class MedalionEight
    {
        private string _name;
        private int _age;
        private int _lvl;
        private int _lifes;
        

        public MedalionEight(string name, int age,int lvl,int lifes) 
        {
            _name = name;
            _age = age;
            _lvl = lvl;
            _lifes = lifes;
        }
        public void showStats()
        {
            bool skip = false;
            Console.WriteLine("8: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                skip = true;
            }

            if (!skip)
            {
                Console.WriteLine($"Welcome {_name}, we welcome you to the world of the living.");
                Console.WriteLine($"You are currently {_age} years old and you are lvl {_lvl} and you have {_lifes} lifes left");
            }
        }


        
    }
}
