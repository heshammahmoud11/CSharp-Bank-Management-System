using System;

using BankManagementSystem.Services.Auth;
using BankManagementSystem.Models;


namespace BankManagementSystem.UI.Screens.Auth
{
    public class clsLoginScreen : clsScreen
    {
        private const int MaxAttempts = 3;
        // Constructor Injection
        private clsAuthService _service;
        public clsLoginScreen(clsAuthService service)
        {
            _service = service ;
        }

        public clsUser? ShowLoginScreen()
        {
            DrawHeader("*** Login Screen ***"); 


            for(int i = 1; i <= MaxAttempts; i++)
            {
                string userName = clsInputReader.ReadText("Username: ");
                string password = clsInputReader.ReadPassword("Password: ");

                clsUser? user = _service.Login(userName, password);

                // Login Successed
                if(user != null) return user;


                // Login Faild
                Console.WriteLine("\nInvalid UserName or Password.");

                int left = MaxAttempts - i;
                if(left > 0)
                    Console.WriteLine($"You have {left} {(left == 1 ? "try" : "tries")} Left.\n");
                
            }

            Console.WriteLine("System is Locked, try again later.");
            return null;
            
        }
    }
}