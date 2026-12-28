using System;
using System.IO;

using BankManagementSystem.Services; 
using BankManagementSystem.UI.Menus; 
using BankManagementSystem.Repositories;
using BankManagementSystem.UI.Screens.Auth;
using BankManagementSystem.Services.Auth;
using BankManagementSystem.Models;

namespace BankManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            // IClientRepository clients = new clsClientRepository();
            // ITransactionRepository transactions = new clsTransactionRepository();
            // var bank = new clsBankService(clients, transactions);
            // clsMainMenu start = new clsMainMenu(bank);
            // start.ShowMainMenu();

            //-------------------
            // IUserRepository user = new clsUserRepository();
            // var Auth = new clsAuthService(user);

            clsLoginScreen login = new clsLoginScreen(new clsAuthService(new clsUserRepository()));

            clsUser? test = login.ShowLoginScreen();

            if(test == null ) return;
            Console.WriteLine($"\nWelcome {test.UserName} ( {test.Role} )");

        }
    }
}