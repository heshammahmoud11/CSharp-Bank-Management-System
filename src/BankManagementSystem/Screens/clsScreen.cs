using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;



namespace BankManagementSystem.Screens
{
    public abstract class clsScreen
    {
        private const int Width = 40;
        private const string AppName = "Bank Management System";
        private static string CenterTxt(string txt)
        {
            return txt.PadLeft((Width + txt.Length) / 2);
        }
        protected static void DrawHeader(string title)
        {
            Console.Clear();
            
            Console.WriteLine(new string('=', Width));
            Console.WriteLine(CenterTxt(AppName));
            Console.WriteLine(new string('=', Width));
            Console.WriteLine(CenterTxt(title));
            Console.WriteLine(); // new line
        }

        protected static void DrawLine(int width, char str = '-')
        {
            Console.WriteLine(new string(str, width));
        }

        protected static void ShowClientCard(clsClient client)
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
        protected static void ShowAccountSummary(clsClient client)
        {
            Console.WriteLine();
            Console.WriteLine("--------- Account Summary ---------");
            Console.WriteLine($"Account Number : {client.AccountNumber}");
            Console.WriteLine($"Full Name      : {client.FirstName} {client.LastName}");
            Console.WriteLine($"Balance        : {client.Balance:N2}");
            Console.WriteLine("----------------------------------");
        }

        protected static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any Key to go Back."); 
            Console.ReadKey(true);
        }

        protected static clsClient? ReadExistingClient(clsBankService bank)
        {
            clsClient? client;
            bool searchAgain = false;
            do
            {    
                string accountNumber = clsInputReader.ReadText("Enter The Account Number: ");
                client = bank.FindClient(accountNumber);

                if(client == null)
                {
                    Console.WriteLine($"Acount Number [{accountNumber}] is not found.");
                    searchAgain = clsInputReader.ReadYesNo("\nDo You want to Enter Another Account Number?");
                }   
            }while(client == null && searchAgain);

            return client;
        }

        protected static void ShowResultMessage(clsBankService.enClientOperationResult result, string successMessage)
        {
            switch(result)
            {
                case clsBankService.enClientOperationResult.eInvalidData :
                {
                    Console.WriteLine("Invalid data: fields can't be empty or contain \"#//#\".");
                    break; 
                }
                case clsBankService.enClientOperationResult.eInsufficientBalance :
                {
                    Console.WriteLine("Insufficient balance.");
                    break; 
                }
                case clsBankService.enClientOperationResult.eNotFound :
                {
                    Console.WriteLine("Accont Number Not found.");
                    break; 
                }
                case clsBankService.enClientOperationResult.eAlreadyExists :
                {
                    Console.WriteLine($"Account number already exists.");
                    break; 
                }
                case clsBankService.enClientOperationResult.eSavedFailed :
                {
                    Console.WriteLine("Couldn't save the client to the file. Please try again.");
                    break; 
                }
                case clsBankService.enClientOperationResult.eSuccess :
                {
                    Console.WriteLine(successMessage);
                    break; 
                }
            }
        
        }
    }

}   