using System;
using BankManagementSystem.Services;
using BankManagementSystem.UI.Screens.Employee;



namespace BankManagementSystem.UI.Menus
{
    public class clsManageClientsMenu : clsScreen
    {
        private readonly clsBankService _bank;
        public clsManageClientsMenu(clsBankService bank)
        {
            _bank = bank;
        }
        private enum enManageClientMenuOptions
        {
            eListClients = 1, eAddNewClient = 2, eFindClient = 3,
            eDeleteClient = 4, eUpdateClient = 5,eBack2EmployeeMenu = 0
        }

        private int ReadMenuOption()
        {
            Console.WriteLine("\nChoose what do you want to do ? ");
            while(true)
            {
                string? option = Console.ReadLine();

                if(int.TryParse(option, out int result) && Enum.IsDefined(typeof(enManageClientMenuOptions), result))
                {
                    return result;
                }

                Console.WriteLine("\nInValid Number, Please Enter a valid Choice!.");
            }
        }

        private void ShowListClientsScreen()
        {
            // Logic
            clsListAllClients clientsList = new clsListAllClients(_bank);
            clientsList.ShowAllClients();
        }
        private void ShowAddNewClientScreen()
        {
            // Logic
            clsAddNewClientScreen addClient = new clsAddNewClientScreen(_bank);
            addClient.ShowAddNewClientScreen(); 
        }
        private void ShowFindClientScreen()
        {
            // Logic
            clsFindClientScreen findClient = new clsFindClientScreen(_bank);
            findClient.ShowFindClientScreen();
        }
        private void ShowDeleteClientScreen()
        {
            // Logic
            clsDeleteClientScreen Delete_Client = new clsDeleteClientScreen(_bank);
            Delete_Client.ShowDeleteClientScreen();
        }
        private void ShowUpdateClientScreen()
        {
            clsUpdateClientScreen updateClient = new clsUpdateClientScreen(_bank);
            updateClient.ShowUpdateClientScreen();
        }


        private bool PerformEmployeeOption(enManageClientMenuOptions option)
        {
            switch(option)
            {
                case enManageClientMenuOptions.eListClients :
                {
                    ShowListClientsScreen();
                    return true;    
                }
                case enManageClientMenuOptions.eAddNewClient :
                {
                    ShowAddNewClientScreen();
                    return true;   
                }
                case enManageClientMenuOptions.eFindClient :
                {
                    ShowFindClientScreen();
                    return true;
                }
                case enManageClientMenuOptions.eDeleteClient :
                {
                    ShowDeleteClientScreen();
                    return true;    
                }
                case enManageClientMenuOptions.eUpdateClient :
                {
                    ShowUpdateClientScreen();
                    return true;   
                }
                case enManageClientMenuOptions.eBack2EmployeeMenu :
                {
                     return false;   
                }
            }

            return true;
        }

        public void ShowManageClientsMenu()
        {   
            do
            {   
                clsScreen.DrawHeader("** Manage Clients Screen **");
                Console.WriteLine("[1] List All Clients ");
                Console.WriteLine("[2] Add New Client ");
                Console.WriteLine("[3] Find Client ");
                Console.WriteLine("[4] Delete Client ");
                Console.WriteLine("[5] Update Client");
                Console.WriteLine("[0] Back to Employee Menu");
            }while(PerformEmployeeOption((enManageClientMenuOptions)ReadMenuOption()));  
        }
    }
}