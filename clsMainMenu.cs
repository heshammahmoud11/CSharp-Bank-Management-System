using System;


namespace BankManagementSystem
{
    internal class clsMainMenu
    {
        public enum enMainMenuOptions
        {
            eClient = 1, eEmployee  = 2, eExist = 0
        }
        private int ReadMenuOption()
        {
            while(true)
            {
                Console.WriteLine("Please Chose your Role!");
                string? optoin = Console.ReadLine();
                
                // Here we check on * valid integer number , * Exist in the last Enum
                if(int.TryParse(optoin, out int Num) && Enum.IsDefined(typeof(enMainMenuOptions), Num))
                {
                    return Num;
                }
                Console.WriteLine("Invalid Choice, Please Enter a Valid Number.");
            }
            
        }

        public void ShowClientMenu()
        {
            // Coming Soon
        }
        public void ShowEmployeeMenu()
        {
            // Coming Soon
        }


        public void PerformMainMenuOption(enMainMenuOptions option)
        {
            switch(option)
            {
                case enMainMenuOptions.eClient :
                {
                    ShowClientMenu();
                    break;
                }
                case enMainMenuOptions.eEmployee :
                {
                    ShowEmployeeMenu();
                    break; 
                }
                case enMainMenuOptions.eExist :
                {
                    break;  
                }
            }
        }
        public void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("\t------ Welcome to The Bank System ------\n");
            Console.WriteLine("\t------ Main Menu Screen ------\n");
            Console.WriteLine("\t[1] I am a Client.\n");
            Console.WriteLine("\t[2] I am an Employee\n");
            Console.WriteLine("\t[0] Exist\n");
            PerformMainMenuOption((enMainMenuOptions) ReadMenuOption());
        }
    }
}