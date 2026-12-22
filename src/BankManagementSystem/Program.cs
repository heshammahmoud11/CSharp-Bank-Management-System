using System;
using System.IO;

namespace BankManagementSystem
{
    internal class Hesham
    {
        static void Main(string[] args)
        {
            clsBankService _bank = new clsBankService();
            clsMainMenu start = new clsMainMenu(_bank);
            start.ShowMainMenu();
        }
    }
}