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

        private string ReadText(string question)
        {
            while(true)
            {
                Console.Write(question);
                string? accNum = Console.ReadLine();

                if(string.IsNullOrWhiteSpace(accNum))
                {
                    Console.WriteLine("This Field Can't be empty, please try again");
                    continue;
                }
                return accNum.Trim();
            }
        }

        private string ReadNewAccountNumber()
        {
            string? accNumber = ReadText("Enter The New Account Number: ");

            while(_bank.IsClientExists(accNumber))
            {
                Console.WriteLine($"This Account Number [ {accNumber} ] Already Exists, Please Enter another one.");
                accNumber =  ReadText("Enter The New Client Number: ");
            }

            return accNumber;
        }

        private decimal ReadBalance(string question)
        {
            while(true)
            {
                Console.Write(question);
                string? input = Console.ReadLine();

                if(decimal.TryParse(input, out decimal balance) && balance >= 0)
                {
                    return balance;
                }
                Console.WriteLine("Please, Enter a valid Amount.(0 or more)");
            }
        }

        private clsClient ReadClientInfo(string accountNumber)
        {

            string firstName   = ReadText("Enter The First Name: ");
            string lastName    = ReadText("Enter The Last Name: ");
            string email       = ReadText("Enter The Email: ");
            string phoneNumber = ReadText("Enter The Phone Number: ");
            decimal balance    = ReadBalance("Enter The balance: ");

            return new clsClient(accountNumber, firstName, lastName, email, phoneNumber, balance);
            
        }

        private static void ShowResultMessage(clsBankService.enAddNewClientResult result, string accountNumber)
        {
            switch(result)
            {
                case clsBankService.enAddNewClientResult.eInvalidData :
                {
                    Console.WriteLine("Invalid data: fields can't be empty or contain \"#//#\".");
                    break; 
                }
                case clsBankService.enAddNewClientResult.eAlreadyExists :
                {
                    Console.WriteLine($"Account number [{accountNumber}] already exists.");
                    break; 
                }
                case clsBankService.enAddNewClientResult.eSaveFaild :
                {
                    Console.WriteLine("Couldn't save the client to the file. Please try again.");
                    break; 
                }
                case clsBankService.enAddNewClientResult.eSuccess :
                {
                    Console.WriteLine($"Client [{accountNumber}] added successfully.");
                    break; 
                }
            }
  
        }

        private static bool ReadYesNo(string question)
        {
            while(true)
            {
                Console.WriteLine($"{question} [Y/N]");
                string ? input = Console.ReadLine()?.Trim();

                if(string.Equals(input, "Y", StringComparison.OrdinalIgnoreCase)) return true;
                if(string.Equals(input, "N", StringComparison.OrdinalIgnoreCase)) return false;

                Console.WriteLine("Please Enter Y or N");
            }
        }

        private void ShowClientSummary(clsClient client)
        {
            Console.WriteLine();
            Console.WriteLine("--------- Client Summary ---------");
            Console.WriteLine($"Account Number : {client.AccountNumber}");
            Console.WriteLine($"Full Name      : {client.FirstName} {client.LastName}");
            Console.WriteLine($"Email          : {client.Email}");
            Console.WriteLine($"Phone Number   : {client.PhoneNumber}");
            Console.WriteLine($"Balance        : {client.Balance:N2}");
            Console.WriteLine("----------------------------------");
        }

        public void ShowAddNewClientScreen()
        {
            DrawHeader("** Add New Client Screen **");
            
            string accountNumber = ReadNewAccountNumber(); 

            clsClient client = ReadClientInfo(accountNumber);

            // Show Clients Summary to Employee Before Save
            ShowClientSummary(client);

            bool IsSave = ReadYesNo("\nDo You Want to Save The Client Info");

            if(!IsSave)
            {
                Console.WriteLine("\nClient Data was not Saved");
                Pause();
                return;
            }

            clsBankService.enAddNewClientResult SaveClient = _bank.AddNewClient(client);
            ShowResultMessage(SaveClient, accountNumber);
            Pause();
        

            // check about user input

            



        }
    }
}