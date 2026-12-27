using System;
using BankManagementSystem.UI;

namespace BankManagementSystem.UI.Screens.Auth
{
    public class clsLoginScreen : clsScreen
    {

        public void LoginScreen()
        {
            DrawHeader("*** Login Screen ***"); 
            
            string userName = clsInputReader.ReadText("Username: ");
            string password = clsInputReader.ReadPassword("Password: ");

            
        }
    }
}