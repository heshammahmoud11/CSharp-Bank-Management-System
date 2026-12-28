using System;
using BankManagementSystem.Services;
using BankManagementSystem.UI.Screens.Client;

namespace BankManagementSystem.UI.Menus
{
    public class clsEmployeeMenu : clsScreen
    {
        private readonly clsBankService  _bank;
        public clsEmployeeMenu (clsBankService bank)
        {
            _bank = bank;
        }
        private enum enEmployeeMenuOptions
        {
            eManageClients = 1, 
            eOpenAccount4Client = 2, 
            eCloseAccount = 3,
            ePendingTransfers = 4, 
            eLogout = 0
        }
        private int ReadMenuOption()
        {
            Console.WriteLine("\nChoose what do you want to do ? ");
            while(true)
            {
                string? option = Console.ReadLine();

                if(int.TryParse(option, out int result) && Enum.IsDefined(typeof(enEmployeeMenuOptions), result))
                {
                    return result;
                }

                Console.WriteLine("\nInValid Number, Please Enter a valid Choice!.");
            }
        }

        private void ShowManageClientsScreen()
        {
            
        }
        private void ShowOpenAccountScreen()
        {
            
        }
        private void ShowCloseAccountScreen()
        {
            
        }
        private void ShowPendingTransfersScreen()
        {
            
        }

        private bool PerformEmployeeMenu(enEmployeeMenuOptions option)
        {
            switch(option)
            {
                case enEmployeeMenuOptions.eManageClients :
                {
                    ShowManageClientsScreen();
                    return true;
                }
                case enEmployeeMenuOptions.eOpenAccount4Client :
                {
                    ShowOpenAccountScreen();
                    return true;
                }
                case enEmployeeMenuOptions.eCloseAccount :
                {
                    ShowCloseAccountScreen();
                    return true;
                }
                case enEmployeeMenuOptions.ePendingTransfers :
                {
                    ShowPendingTransfersScreen();
                    return true;
                }
                case enEmployeeMenuOptions.eLogout :
                {
                    return false;
                }
            }

            return true;
        }

        


        public void ShowEmployeeMenu()
        {
            do
            {
                DrawHeader("*** Employee Menu Screen ***");
                Console.WriteLine("[1] Manage Clients ");
                Console.WriteLine("[2] Open Account  ");
                Console.WriteLine("[3] Close Account");
                Console.WriteLine("[4] Pending Transfers");
                Console.WriteLine("[0] Logout");
            }while(PerformEmployeeMenu((enEmployeeMenuOptions)ReadMenuOption()));
        }

    }
}