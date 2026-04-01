using System;
using System.Collections.Generic;
using System.Text;

namespace Banking_Taskk
{
    internal class Account
    {
        private string _ownerName;
        private double _balance;
        private readonly string _accountNumber;
        private static int _accountCounter = 0;
        public string OwnerName { get; set; }
        public double Balance { get; set { if (value >= 0) _balance = value; else Console.WriteLine("Balance can't be negative"); } }

        public Account(string ownerName, double balance)
        {
            _ownerName = ownerName;
            _balance = balance;
            _accountNumber = Guid.NewGuid().ToString();
            _accountCounter++;
            Bank.TotalAccount++;
        }
        public void Deposit(double amount)
        {
            if (amount >= 0)
            {
                _balance = _balance + amount;
            }
            else
            {
                Console.WriteLine("Amount can't be negative");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                _balance = _balance - amount;
            }
            else
            {
                Console.WriteLine("Amount can't be higher than balance");
            }
        }
    }
}
