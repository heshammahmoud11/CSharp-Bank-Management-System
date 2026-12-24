using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;



namespace BankManagementSystem.UI.Screens.Employee{
    public class clsUpdateClientScreen : clsScreen
    {
        private readonly clsBankService _bank;
        public clsUpdateClientScreen (clsBankService bank)
        {
            _bank = bank;
        }

        private clsClient ReadClientInfo2Update(clsClient current)
        {
            string firstName   =  clsInputReader.ReadText("Enter First Name: ");
            string lastName    =  clsInputReader.ReadText("Enter Last Name: ");
            string email       =  clsInputReader.ReadText("Enter Email : ");
            string phoneNumber =  clsInputReader.ReadText("Enter Phone Number : ");

            return new clsClient(current.AccountNumber, firstName,lastName, email, phoneNumber, current.Balance);
        }

        public void ShowUpdateClientScreen()
        {
            DrawHeader("*** Update Client Screen ***");

            clsClient? client  = ReadExistingClient(_bank);
            
            if(client == null)
            {
                Pause();
                return;
            }

            ShowClientCard(client);

            bool confirmUpdate = clsInputReader.ReadYesNo("\nDo you want to Update this Client Info ?");

            if(!confirmUpdate)
            {
                Console.WriteLine("Client Info was Not Updated.");
                Pause();
                return;
            }

            clsClient newInfo = ReadClientInfo2Update(client);

            enClientOperationResult result = 
            _bank.UpdateClientInfo(client.AccountNumber, newInfo);

            ShowResultMessage(result, $"Client [{client.AccountNumber}] Updated Successfully.");

            // Print Updated Client Card
            if(result == enClientOperationResult.eSuccess)
            {
               clsClient? UpdatedClient = _bank.FindClient(newInfo.AccountNumber);
               if(UpdatedClient != null)   
                ShowClientCard(UpdatedClient);        
            }
            Pause(); 
        }
    }
}