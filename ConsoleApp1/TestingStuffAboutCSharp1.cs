using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class TestingStuffAboutCSharp1
       
    { 
        public void testCSharp()
        {//you can chance the sub to main to make this code run but you'd have to chance the main in Program.cs

            Console.WriteLine(checkIfNumberIsPositive(5));
        }
        private static bool checkIfNumberIsPositive(int number)
        {
            return number > 0;
        }
        
    }
}
