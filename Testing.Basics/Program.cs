using System;
using Testing.Basics.Bank;
using Testing.Basics.Math;

namespace Testing.Basics
{
    class Program
    {
        static void Main(string[] args)
        {
            var calc = new Calculator();
            var sum = calc.Add(10, 20);
            Console.WriteLine($"Sum = {sum}");
            // var ba = new BankAccount(0);
            // ba.Deposit(500);
            // Console.WriteLine($"Balance  = {ba.Balance}");
        }
    }
}
