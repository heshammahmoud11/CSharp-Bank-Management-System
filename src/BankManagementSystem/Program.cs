using System;
using System.IO;

using BankManagementSystem.Services; 
using BankManagementSystem.UI.Menus; 
using BankManagementSystem.Repositories;
using BankManagementSystem.UI;

namespace BankManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            IClientRepository clients = new clsClientRepository();
            ITransactionRepository transactions = new clsTransactionRepository();
            var bank = new clsBankService(clients, transactions);
           
            clsMainMenu start = new clsMainMenu(bank);
            start.ShowMainMenu();
            
     

        }
    }
}