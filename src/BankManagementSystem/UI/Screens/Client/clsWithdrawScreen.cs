using System; 
using BankManagementSystem.Services;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;


namespace BankManagementSystem.UI.Screens.Client
{
    public class clsWithdrawScreen : clsScreen
    {
        private readonly clsBankService _bank;
        private readonly string _accountNumber;
        public clsWithdrawScreen (clsBankService bank, string accountNumber)
        {
            _bank = bank;
            _accountNumber = accountNumber;
        }


        public void ShowWithdrawScreen()
        {
            DrawHeader("*** WithDraw Screen ***");
             
            clsClient? client = _bank.FindClient(_accountNumber);

            if(client == null)
            {
                Console.WriteLine("Account Not Found.");
                Pause();
                return;
            }

            ShowAccountSummary(client);

            decimal withdrawAmount = clsInputReader.ReadDecimal("\nEnter The Amount to Withdraw: ");
            bool confirmWithdraw = clsInputReader.ReadYesNo($"\nYou Want to Withdraw: {withdrawAmount:N2}\nYour New Balance will be : {(client.Balance - withdrawAmount):N2}\nAgree? ");

            if(!confirmWithdraw)
            {
                Console.WriteLine("\nWithdraw Has been Cancelled");
                Pause();
                return;
            }

            enClientOperationResult WithdrawResult = _bank.PeformWithdraw(client.AccountNumber, withdrawAmount);

            ShowResultMessage(WithdrawResult, $"The withdraw Transaction Done Successfully.\nThe New Balance : {client.Balance:N2}");
            Pause();
        }
    }
}