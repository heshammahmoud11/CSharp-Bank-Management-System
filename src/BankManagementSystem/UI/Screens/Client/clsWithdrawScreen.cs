using System; 
using BankManagementSystem.Services;
using BankManagementSystem.Models;


namespace BankManagementSystem.UI.Screens.Client
{
    public class clsWithdrawScreen : clsScreen
    {
        private readonly clsBankService _bank;
        public clsWithdrawScreen (clsBankService bank)
        {
            _bank = bank;
        }


        public void ShowWithdrawScreen()
        {
            DrawHeader("*** WithDraw Screen ***");
             
            clsClient? client = ReadExistingClient(_bank);

            if(client == null)
            {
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

            clsBankService.enClientOperationResult WithdrawResult = _bank.PeformWithdraw(client.AccountNumber, withdrawAmount);

            ShowResultMessage(WithdrawResult, $"The withdraw Transaction Done Successfully.\nThe New Balance : {client.Balance:N2}");
            Pause();
        }
    }
}