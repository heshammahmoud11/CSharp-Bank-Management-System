using System;
using BankManagementSystem.Services;
//using BankManagementSystem.UI.Screens.Client;



namespace BankManagementSystem.UI.Menus
{
    internal class clsMainMenu : clsScreen
    {
        private readonly clsBankService _bank;

        public clsMainMenu (clsBankService bank)
        {
            _bank = bank;
        }
        public enum enMainMenuOptions
        {
            eClient = 1, eEmployee  = 2, eExit = 0
        }
        private int ReadMenuOption()
        {
            Console.WriteLine("\nPlease Chose your Role...");
            
            while(true)
            {
                string? optoin = Console.ReadLine();
                
                // Here we check on * valid integer number , * Exist in the last Enum
                if(int.TryParse(optoin, out int Num) && Enum.IsDefined(typeof(enMainMenuOptions), Num))
                {
                    return Num;
                }
                Console.WriteLine("\nInvalid Choice, Please Enter a Valid Number.");
            }
            
        }

        private void ShowClientMenu()
        {
            clsClientScreen client = new clsClientScreen(_bank);
            client.ShowClientScreen();
        }
        private void ShowEmployeeMenu()
        {
            clsEmployeeScreen employee = new clsEmployeeScreen(_bank);
            employee.ShowEmployeeMenu();
        }


        private bool PerformMainMenuOption(enMainMenuOptions option)
        {
            switch(option)
            {
                case enMainMenuOptions.eClient :
                {
                    ShowClientMenu();
                    return true;
                }
                case enMainMenuOptions.eEmployee :
                {
                    ShowEmployeeMenu();
                    return true;
                }
                case enMainMenuOptions.eExit :
                {
                     return false;  
                }
            }
            return true;
        }
        public void ShowMainMenu()
        {
            if(_bank.SkippedLine > 0)
            {
                Console.Clear();
                Console.WriteLine($"⚠ Warning: [{_bank.SkippedLine}] client record(s) could not be read. Please Contact IT.");
                clsScreen.Pause(); 
            }
            do
            {
                
                clsScreen.DrawHeader("** Main Menu Screen **");
                Console.WriteLine("\t[1] I am a Client.");
                Console.WriteLine("\t[2] I am an Employee");
                Console.WriteLine("\t[0] Exit");    
            }
            while(PerformMainMenuOption((enMainMenuOptions) ReadMenuOption()));
        }
    }
}