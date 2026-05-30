using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_on_OOPS
{
    public class olympics
    {
        string playername;
        int gold;
        int silver;
        int bronze;

        public olympics(string playername, int gold)
        {
            this.playername = playername;
            this.gold = gold;
        }
        public olympics(string playername, int gold, int silver)
        {
            this.playername = playername;
            this.gold = gold;
            this.silver = silver;
        }
        public olympics(string playername, int gold, int silver, int bronze)
        {
            this.playername = playername;
            this.gold = gold;
            this.silver = silver;
            this.bronze = bronze;
        }
        public olympics(string playername)
        {
            this.playername = playername;
        }

        public void noofmedals()
        {
            Console.WriteLine("player name is :" + playername);
            Console.WriteLine("Gold medals are :" + gold);
            Console.WriteLine("Silver medals are :"+silver);
            Console.WriteLine("bronze medals are :" + bronze);
        }


    }
}
