using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;


namespace BankManagementSystem.UI.Screens.Employee{
    public  class clsFindClientScreen : clsScreen
    {
        private readonly clsBankService _bank;

        public clsFindClientScreen(clsBankService bank)
        {
            _bank = bank;
        }


        public void ShowFindClientScreen()
        {
            DrawHeader("*** Find Client Screen ***");

             clsClient? client = ReadExistingClient(_bank);

            if(client == null)
            {
                Pause();
                return;
            }
            Console.WriteLine("\nThe Client is Found.");
            ShowClientCard(client);
            Pause();
        }
    }
}