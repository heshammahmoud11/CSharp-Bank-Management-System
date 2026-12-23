using System;
using System.IO;

using BankManagementSystem.Services; 
using BankManagementSystem.Screens; 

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