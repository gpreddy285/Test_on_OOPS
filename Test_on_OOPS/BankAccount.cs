using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_on_OOPS
{
    public class BankAccount
    {
        long AccountNumber;
        double Balance;
        static string BankName;

        public BankAccount(long accountnumber, double balance)
        {
            AccountNumber = accountnumber;
            Balance = balance;
            Console.WriteLine("Instance constructor is calling");
        }
        static BankAccount()
        {
            BankName = "State Bank of India";
        }
        public static void bankname()
        {
            Console.WriteLine("Your bank name is :"+BankName);
        }
        public void Deposit(int amount)
        {
            if (amount > 500)
            {
                Balance = Balance + amount;
                Console.WriteLine("your amount  "+amount+"  is credited in your account :");
                Console.WriteLine("Your total Balance is :" + Balance);
            }
            else
            {
                Console.WriteLine("Minimum deposit is 500 rupees");
            }
        }

        public void Withdrawl(int amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance");
            }
            else
            {
                Balance = Balance - amount;
            Console.WriteLine("Your Withdrawl amount is :" + amount);
                Console.WriteLine("Your Balance is :" + Balance);
            }
        }

    }
}
