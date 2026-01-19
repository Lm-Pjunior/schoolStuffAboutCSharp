using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleApp1
{
    internal class ConstructorPractice
    {
        private string _name;
        private string _sirName;
        private string _gameDesc;
        private bool _alive;
        public ConstructorPractice(string name, string sirName, string gameDesc)
        {
            Console.WriteLine($"Character { _name }werkt");
            _name = name;
            _sirName = sirName;
            _gameDesc = gameDesc;
             name = Console.ReadLine();
        }
    }
} //bij de refrence ga je uiteindelijk ook w
// in the constructor on other sides you fill it in and it will all chance, mayby usefull for the idea i had with
// the applicants