using System;
using System.IO;

using BankManagementSystem.Services; 
using BankManagementSystem.UI.Menus; 
using BankManagementSystem.Repositories;

namespace BankManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            IClientRepository clients = new clsClientRepository();
            var bank = new clsBankService(clients);
           
            clsMainMenu start = new clsMainMenu(bank);
            start.ShowMainMenu();
        }
    }
}