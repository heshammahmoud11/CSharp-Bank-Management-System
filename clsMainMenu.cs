using System;


namespace BankManagementSystem
{
    internal class clsMainMenu
    {
        public static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("\t------ Welcome to The Bank System ------\n");
            Console.WriteLine("\t------ Main Menu Screen ------\n");
            Console.WriteLine("\t[1] Show Clients List\n");
            Console.WriteLine("\t[2] Add New Client\n");
            Console.WriteLine("\t[1] Delete Client\n");
            Console.WriteLine("\t[1] Update Client\n");
            Console.WriteLine("\t[1] Find Client\n");
            Console.WriteLine("\t[1] Transaction\n");
        }
    }
}