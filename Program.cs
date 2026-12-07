using System;
using System.IO;

namespace BankManagementSystem
{
    internal class Hesham
    {
        static void Main(string[] args)
        {

            clsClient client = new clsClient("T1", "Hesham", "Mahmoud", "asdfa@gamilcom", "293289823", 2333);

            Console.WriteLine($"Account Number {client.Deposit(30)}");
            Console.WriteLine($"Accoun Number {client.Deposit(-23)}");
            Console.WriteLine($"Account Number {client.Withdraw(340)}");
            Console.WriteLine($"Account Number {client.Deposit(0)}");
            Console.WriteLine($"Account Number {client.Balance}");
        }
    }
}