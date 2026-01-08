using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Bankaccount
        //class bank account
    {
        int accountNum;
        string accountHolderName;
        double accountBalance;
        public void GetData()
        {
            Console.WriteLine("Enter account Num");
            Console.WriteLine("Enter account holder name");
            Console.WriteLine("Enter account Balance");
        }
        public void Showdata()
        {
            Console.WriteLine("/n---Account Details---");
            Console.WriteLine("accountNum" + accountNum);
            Console.WriteLine("accountHolderName" + accountHolderName);
            Console.WriteLine("accountBalnce" + accountBalance);
        }
        class Program
        {
            static void Main()
            {
                Bankaccount bc = new Bankaccount();
                bc.accountNum = 76;
                bc.accountHolderName = "Aqeel sajjad";
                bc.accountBalance = 150000;

                bc.GetData();
                bc.Showdata();
            }
        }
    }
}
