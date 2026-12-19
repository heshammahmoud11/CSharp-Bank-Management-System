using System;

namespace BankManagementSystem
{
    public class clsAddNewClientScreen : clsScreen
    {
        private readonly clsBankService _bank;

        public clsAddNewClientScreen(clsBankService bank)
        {  
            _bank = bank;
        }

        private string ReadNewAccountNumber()
        {
            string? accNumber = clsInputReader.ReadText("Enter The New Account Number: ");

            while(_bank.IsClientExists(accNumber))
            {
                Console.WriteLine($"This Account Number [ {accNumber} ] Already Exists, Please Enter another one.");
                accNumber =  clsInputReader.ReadText("Enter The New Client Number: ");
            }

            return accNumber;
        }
        private clsClient ReadClientInfo(string accountNumber)
        {

            string firstName   = clsInputReader.ReadText("Enter The First Name: ");
            string lastName    = clsInputReader.ReadText("Enter The Last Name: ");
            string email       = clsInputReader.ReadText("Enter The Email: ");
            string phoneNumber = clsInputReader.ReadText("Enter The Phone Number: ");
            decimal balance    = clsInputReader.ReadDecimal("Enter The balance: ");

            return new clsClient(accountNumber, firstName, lastName, email, phoneNumber, balance);
        }

        private static void ShowResultMessage(clsBankService.enClientOperationResult result, string accountNumber)
        {
            switch(result)
            {
                case clsBankService.enClientOperationResult.eInvalidData :
                {
                    Console.WriteLine("Invalid data: fields can't be empty or contain \"#//#\".");
                    break; 
                }
                case clsBankService.enClientOperationResult.eAlreadyExists :
                {
                    Console.WriteLine($"Account number [{accountNumber}] already exists.");
                    break; 
                }
                case clsBankService.enClientOperationResult.eSavedFailed :
                {
                    Console.WriteLine("Couldn't save the client to the file. Please try again.");
                    break; 
                }
                case clsBankService.enClientOperationResult.eSuccess :
                {
                    Console.WriteLine($"Client [{accountNumber}] added successfully.");
                    break; 
                }
            }
  
        }
        public void ShowAddNewClientScreen()
        {
            DrawHeader("** Add New Client Screen **");
            
            string accountNumber = ReadNewAccountNumber(); 

            clsClient client = ReadClientInfo(accountNumber);

            // Show Clients Summary to Employee Before Save
            ShowClientCard(client);

            bool IsSave = clsInputReader.ReadYesNo("\nDo You Want to Save The Client Info");

            if(!IsSave)
            {
                Console.WriteLine("\nClient Data was not Saved");
                Pause();
                return;
            }

            clsBankService.enClientOperationResult SaveClient = _bank.AddNewClient(client);
            ShowResultMessage(SaveClient, accountNumber);
            Pause();   
        }
    }
}