using System; 
using BankManagementSystem.Services;
using BankManagementSystem.Models;


namespace BankManagementSystem.UI.Screens.Client
{
    public class clsCheckBalanceScreen : clsScreen
    {
        private readonly clsBankService _bank;
        public clsCheckBalanceScreen(clsBankService bank)
        {
            _bank = bank; 
        }


        public void ShowCheckBalanceScreen()
        {
            DrawHeader("*** Check Balance Screen ***");

            clsClient? client = ReadExistingClient(_bank);

            if(client == null)
            {
                Pause();
                return;
            }

            ShowAccountSummary(client);
            Pause();
        }
    }
}