using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management__Get_Set_.school
{
    internal class Account
    {
        private string _ownerName;
        public string Name
        {
            get => _ownerName;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _ownerName = value;
                    return;
                }
                _ownerName = "Unknown owner";
            }
        }
        private string _accountNumber;
        public string AccNumber
        {
            get => _accountNumber;
            set
            {
                if (value.Length == 10)
                {
                    _accountNumber = value;
                    return;
                }
                _accountNumber = "Invalid Account Number";
            }
        }
        private double _balance;
        public double Balance
        {
            get
            {
                return _balance;
            }
            set
            {
                if (value < 0)
                {
                    _balance = 0;
                    return;
                }
                _balance = value;
            }
        }

        public Account()
        {

        }
        public Account(string name, string accnum, double balance)
        {
            Name = name;
            AccNumber = accnum;
            Balance = balance;
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($" Succesful! Balance: {_balance}");
            }
            else
            {
                Console.WriteLine("Incorrect amount.");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount <= _balance)
            {
                _balance -= amount;
                Console.WriteLine($"Succesful! Balance {_balance}");
            }
            else
            {
                Console.WriteLine("Not enough funds");
            }
        }
        public void GetInfo()
        {
            if (Balance < 10)
            {
                Console.WriteLine("Balansiniz azdir, artirmaginiz tovsiye olunur.");
            }
            Console.WriteLine($"Username: {_ownerName}, Acc.Number: {_accountNumber}, Balance: {_balance}");
        }
    }
}
