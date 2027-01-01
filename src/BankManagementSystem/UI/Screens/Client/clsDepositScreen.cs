using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;

namespace BankManagementSystem.UI.Screens.Client
{
    public class clsDepositScreen : clsScreen
    {
        private readonly clsBankService _bank;
        private readonly string _accountNumber; 
        public clsDepositScreen(clsBankService bank, string accountNumber)
        {
            _bank = bank; 
            _accountNumber = accountNumber;
        }


        public void ShowDepositScreen()
        {
            DrawHeader("*** Deposit Screen ****");

            clsClient? client = _bank.FindClient(_accountNumber);

            if(client == null)
            {
                Console.WriteLine("Account Not Found.");
                Pause();
                return;
            }
            
            ShowAccountSummary(client);

            decimal depositAmount = clsInputReader.ReadDecimal("\nEnter The Amount want to Deposit: ");
            Console.WriteLine($"\nYou will deposit : {depositAmount:N2} \nNew Balance will be : {(client.Balance + depositAmount):N2}");
            bool confirmDeposit = clsInputReader.ReadYesNo($"\nConfirm Deposit? ");

            if(!confirmDeposit)
            {
                Console.WriteLine("\nDeposit Has been Cancelled.");
                Pause();
                return;
            }
            

            enClientOperationResult DepositResult = _bank.PerformDeposit(client.AccountNumber, depositAmount);
            ShowResultMessage(DepositResult, $"Deposit Done Successfully.\nThe New Balance : {client.Balance:N2}");

            Pause();
            
        }
    }
}