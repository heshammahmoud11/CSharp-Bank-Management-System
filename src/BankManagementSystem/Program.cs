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

            //------------------- 
            IUserRepository userRepo = new clsUserRepository();
            var Auth = new clsAuthService(userRepo);
            clsLoginScreen login = new clsLoginScreen(Auth);

            clsUser? user = login.ShowLoginScreen();

            if(user == null) return;

            IClientRepository client = new clsClientRepository();
            ITransactionRepository transaction = new clsTransactionRepository();
            clsBankService bank = new clsBankService(client, transaction);

            clsMenuRouter route = new clsMenuRouter(bank);
            route.Route(user); 
            
        }
    }
}