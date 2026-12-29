using System;
using BankManagementSystem.Services;
using BankManagementSystem.UI.Screens.Client;

namespace BankManagementSystem.UI.Menus
{
    public class clsEmployeeMenu : clsScreen
    {
        private readonly clsBankService  _bank;
        private readonly bool _OpenFromAdmin;
 
        public clsEmployeeMenu (clsBankService bank,bool OpenFromAdmin = false )
        {
            _bank = bank;
            _OpenFromAdmin = OpenFromAdmin;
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
            clsManageClientsMenu clients = new clsManageClientsMenu(_bank);
            clients.ShowManageClientsMenu();
        }
        private void ShowOpenAccountScreen()
        {
            
            Console.WriteLine("Comming Soon.");
            Pause();
        }
        private void ShowCloseAccountScreen()
        {
           
            Console.WriteLine("Comming Soon.");
            Pause();
        }
        private void ShowPendingTransfersScreen()
        {
            
            Console.WriteLine("Comming Soon.");
            Pause();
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
                Console.WriteLine("\t[1] Manage Clients ");
                Console.WriteLine("\t[2] Open Account  ");
                Console.WriteLine("\t[3] Close Account");
                Console.WriteLine("\t[4] Pending Transfers");
                Console.WriteLine(_OpenFromAdmin ? "\t[0] Back" : "\t[0] Logout");
             
            }while(PerformEmployeeMenu((enEmployeeMenuOptions)ReadMenuOption()));
        }

    }
}