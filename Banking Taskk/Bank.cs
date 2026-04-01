using System;
using System.Collections.Generic;
using System.Text;

namespace Banking_Taskk
{
    internal class Bank
    {
        private const string _bankName = "CodeBank";
        private static int _totalAccounts=0;
        private static readonly DateTime _createdDate;
        public static  int TotalAccount{ get; set; }
        static  Bank( )
        {
            _createdDate = DateTime.Now;
        }
        public static void ShowBankInfo()
        {
            Console.WriteLine($"BankName:{_bankName}");
            Console.WriteLine($"TotalAccount:{_totalAccounts}");
            Console.WriteLine($"CreatedDate:{_createdDate}");
        }
    }
}
