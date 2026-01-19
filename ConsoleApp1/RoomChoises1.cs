using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class RoomChoises1
    {
        public void chooseRoom()
        {
            Console.WriteLine(checkRoomChoise("Shooting range"));
        }
private static bool checkRoomChoise(string place)
        {
            return place == "Shooting range";
        }


      



    }

   }

