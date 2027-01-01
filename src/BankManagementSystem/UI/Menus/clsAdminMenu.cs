using System;
using System.Runtime.InteropServices;
using BankManagementSystem.Services;

namespace BankManagementSystem.UI.Menus
{
    public class clsAdminMenu : clsScreen
    {
        private readonly clsBankService _bank;

        public clsAdminMenu (clsBankService bank)
        {
            _bank = bank;
        }
        private enum enAdminMenuOption
        {
            eManageEmployees = 1, 
            eUpdateExchange  = 2, 
            eEmployeeMenu = 3,
            eLogout = 0
        }
        private int ReadMenuOption()
        {
            Console.WriteLine("\nChoose Want you Want to do ...");
            
            while(true)
            {
                string? option = Console.ReadLine();
                
                // Here we check on * valid integer number , * Exist in the last Enum
                if(int.TryParse(option, out int Num) && Enum.IsDefined(typeof(enAdminMenuOption), Num))
                {
                    return Num;
                }
                Console.WriteLine("\nInvalid Choice, Please Enter a Valid Number.");
            }
            
        }

        private void ShowManageEmployeeMenu()
        {
            Console.WriteLine("Comming Soon");
            Pause();
            
        }
        private void ShowUpdateExchangeRate()
        {
            Console.WriteLine("Comming Soon");
            Pause();
        }
        private void ShowEmployeeMenu()
        {
            clsEmployeeMenu empScreen = new clsEmployeeMenu(_bank, true);
            empScreen.ShowEmployeeMenu();
        }

        private bool PerformAdminMenuOption(enAdminMenuOption option)
        {
            switch(option)
            {
                case enAdminMenuOption.eManageEmployees :
                {
                    ShowManageEmployeeMenu();
                    return true;
                }
                case enAdminMenuOption.eUpdateExchange :
                {
                    ShowUpdateExchangeRate();
                    return true;
                }
                case enAdminMenuOption.eEmployeeMenu :
                {
                    ShowEmployeeMenu();
                    return true;
                }
                case enAdminMenuOption.eLogout :
                {
                    return false;
                }
                
            }
            return true;
        }

        public void ShowAdminMenu()
        {
            do
            { 
                DrawHeader("** Admin Menu Screen **");
                Console.WriteLine("\t[1] Manage Employee.");
                Console.WriteLine("\t[2] Update Exchange Rate.");
                Console.WriteLine("\t[3] Employee Menu");
                Console.WriteLine("\t[0] Logout");    
            }
            while(PerformAdminMenuOption((enAdminMenuOption)ReadMenuOption()));
        }
    }
}