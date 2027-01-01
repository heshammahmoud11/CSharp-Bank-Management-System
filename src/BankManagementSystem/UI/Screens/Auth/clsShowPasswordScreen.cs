using System;
using BankManagementSystem.Models;
using BankManagementSystem.Services.Auth;

namespace BankManagementSystem.UI.Screens
{
    public class clsShowPasswordScreen : clsScreen
    {
        private readonly clsAuthService _serv;
        
        public clsShowPasswordScreen(clsAuthService serv)
        {
            _serv = serv ;
        }
        public void Show(clsUser user)
        {
            DrawHeader("*** Change Password Screen. ***");

            Console.WriteLine("You Must change the password before Login.");

            while(true)
            {               
                string newPassword = clsInputReader.ReadPassword("\nEnter New Password: ");
                string confirm = clsInputReader.ReadPassword("Confirm New Password: ");

                if(newPassword != confirm)
                {
                    Console.WriteLine("\nPassword doesn't  match. Try again.");
                    continue;
                }

                if(!_serv.UpdatePassword(user, newPassword))
                {
                    Console.WriteLine("\npassword should be at least 6 characters" + 
                                        " and different from the current one.");
                    continue;
                }
                Console.WriteLine("\nPassword Updated Successfully");
                Pause();
                return;

            }

        }
    }
}