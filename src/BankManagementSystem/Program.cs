using System;
using System.IO;

using BankManagementSystem.Services; 
using BankManagementSystem.UI.Menus; 

namespace BankManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            clsBankService _bank = new clsBankService();
            clsMainMenu start = new clsMainMenu(_bank);
            start.ShowMainMenu();
        }
    }
}