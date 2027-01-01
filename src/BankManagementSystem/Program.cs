using System;
using System.IO;

using BankManagementSystem.Services; 
using BankManagementSystem.UI.Menus; 
using BankManagementSystem.Repositories;
using BankManagementSystem.UI.Screens.Auth;
using BankManagementSystem.Services.Auth;
using BankManagementSystem.Models;
using BankManagementSystem.UI;
using BankManagementSystem.UI.Screens;
using BankManagementSystem.UI.Screens.Client;

namespace BankManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {

            //------------------- 
            while(true)
            {
                
                IUserRepository userRepo = new clsUserRepository();
                var Auth = new clsAuthService(userRepo);
                clsLoginScreen login = new clsLoginScreen(Auth);

                clsUser? user = login.ShowLoginScreen();


                if(user == null) return;

                if(user.MustChangePassword)
                {
                   
                     var screen = new clsShowPasswordScreen(Auth);
                     screen.Show(user);
                }

                IClientRepository client = new clsClientRepository();
                ITransactionRepository transaction = new clsTransactionRepository();
                clsBankService bank = new clsBankService(client, transaction, userRepo);

                clsMenuRouter route = new clsMenuRouter(bank);
                route.Route(user); 
            }
            
        }
    }



    /*
        Step 6: Users + login
        ✅ enums, clsUser, Users.txt, user repository (Find)
        ✅ auth service (Login) + login screen (3 tries, masked password)
        ✅ 6a  menu router + admin / employee / manage-clients menus
        ✅ 6b  client menu uses the logged-in account (no more "enter account number")
        ⬜     add the "Account not found" messages + commit           ← right now (5 min)
        ⬜ 6c  change password at first login                          ← next (Dec 29)
        ⬜ 6d  logout → back to the login screen                       (Dec 29)
        ⬜ 6e  adding a client also creates their login                (Dec 30)
        ⬜ 6f  test everything → PR → merge Step 6                     (Dec 30)

        Step 7: Permissions                                              (Dec 31)
        ⬜ 7a  the manage-clients menu shows only allowed options
        ⬜ 7b  the service refuses actions without permission (or move to v2.1 if late)

        Step 13: Release v2.0                                            (Dec 31)
        ⬜ typo fixes, unused usings, README + diagram, tag v2.0 🎉
    
     */ 
}