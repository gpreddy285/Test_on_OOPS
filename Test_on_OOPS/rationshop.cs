using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_on_OOPS
{
    internal class rationshop
    {
        static string rationshopname;
        string holdername;
        int ricequantity;
        public rationshop(string holdername, int ricequantity)
        {
            this.holdername = holdername;
            this.ricequantity = ricequantity;
        }
        static rationshop()
        {
            rationshopname = "cjr ration shop";
        }
        public void holderdetails()
        {
            Console.WriteLine("Ration holder name :" + holdername);
            Console.WriteLine("Rice quantity per person:" + ricequantity);
            Console.WriteLine("ration shop name is :" + rationshopname);
        }

    }
}
