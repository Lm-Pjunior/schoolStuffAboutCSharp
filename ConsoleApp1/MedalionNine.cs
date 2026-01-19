using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class MedalionNine
    {
        private string _name;
        private int _dmg;
        private string _description;
        private bool _skip = false;

        public MedalionNine(string name, int dmg, string description) 
        {
            _name = name;
            _dmg = dmg;
            _description = description;
            
        }
        public void showStats()
        {
            
            Console.WriteLine("9: Would you like to skip? y/n");
            string pleaseSkip = Console.ReadLine();
            if (pleaseSkip == "y")
            {
                _skip = true;
            }

            if (!_skip)
            {
                Console.WriteLine($"You have aquired {_name}");
                Console.WriteLine($"{_name} deals {_dmg} damage");
                Console.WriteLine($"{_description}");


            }
        }

        public int weaponUpgrade()
        {
            if (!_skip)
            {

            }
            return _dmg;
        }
    }
}
