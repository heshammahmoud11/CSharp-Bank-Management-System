using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;

namespace BankManagementSystem.UI.Screens.Employee{
    public class clsDeleteClientScreen  : clsScreen
    {
        private readonly clsBankService _bank;

        public clsDeleteClientScreen(clsBankService bank)
        {
            _bank = bank;
        }

        public void ShowDeleteClientScreen()
        {
            DrawHeader("*** Delete Client Screen ***"); 

            clsClient? client = ReadExistingClient(_bank);

            if(client == null)
            {
                Pause();
                return;
            }

            ShowClientCard(client);
            bool confirmDelete = clsInputReader.ReadYesNo("\nDo You want to Delete This Client?");
            if(!confirmDelete)
            {
                Console.WriteLine("Client Was NOT Deleted.");
                Pause();
                return;
            }

            enClientOperationResult result = _bank.DeleteClient(client.AccountNumber);
            ShowResultMessage(result, $"Client with Account Number [{client.AccountNumber}] Deleted Successfully.");
            Pause();
        }
        
    }
}