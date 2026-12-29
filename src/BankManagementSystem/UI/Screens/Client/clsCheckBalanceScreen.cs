using System; 
using BankManagementSystem.Services;
using BankManagementSystem.Models;


namespace BankManagementSystem.UI.Screens.Client
{
    public class clsCheckBalanceScreen : clsScreen
    {
        private readonly clsBankService _bank;
        private readonly string _accountNumber;
        public clsCheckBalanceScreen(clsBankService bank, string accountNumber)
        {
            _bank = bank; 
            _accountNumber = accountNumber;
        }


        public void ShowCheckBalanceScreen()
        {
            DrawHeader("*** Check Balance Screen ***");

            clsClient? client = _bank.FindClient(_accountNumber);

            if(client == null)
            {
                Console.WriteLine("Account Not Found.");
                Pause();
                return;
            }

            ShowAccountSummary(client);
            Pause();
        }
    }
}