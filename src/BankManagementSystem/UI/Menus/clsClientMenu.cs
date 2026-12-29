using System;
using BankManagementSystem.Services;
using BankManagementSystem.UI.Screens.Client;



namespace BankManagementSystem.UI.Menus
{
    public class clsClientMenu : clsScreen
    {
        private readonly clsBankService _bank;
        private readonly string _accountNumber;
        public clsClientMenu (clsBankService bank, string accountNumber)
        {
            _bank = bank;
            _accountNumber = accountNumber;
        }
        private enum enClientScreenOptions
        {
            eDeposit = 1,
            eWithdraw = 2, 
            eCheckBalance = 3,
            eTransactionHistory = 4, 
            eLogout = 0
        }

        private int ReadMenuOption()
        {
            Console.WriteLine("\nWhat do you want to do ?");
            while(true)
            {
                string ? option = Console.ReadLine();

                if(int.TryParse(option, out int result) && Enum.IsDefined(typeof(enClientScreenOptions), result))
                {
                   return result; 
                }

                Console.WriteLine("\nInvalid Choice, Please Enter a valid Number!");


            }
        }

        // Client Options

        private void ShowDepositScreen()
        {
           // Logic   
           clsDepositScreen deposit = new clsDepositScreen(_bank, _accountNumber);
           deposit.ShowDepositScreen();
        }
        private void ShowWithdrawScreen()
        {
           // Logic   
           clsWithdrawScreen withdraw = new clsWithdrawScreen(_bank, _accountNumber);
           withdraw.ShowWithdrawScreen();
            
        }
        private void ShowCheckBalanceScreen()
        {
           // Logic   
           clsCheckBalanceScreen checkBalance =  new clsCheckBalanceScreen(_bank, _accountNumber);
           checkBalance.ShowCheckBalanceScreen();
            
        }
        private void ShowTransactionHistoryScreen()
        {
           // Logic   
           clsTransactionHistoryScreen transaction = new clsTransactionHistoryScreen(_bank, _accountNumber);
           transaction.ShowTransactoinHistoryScreen(); 
            
        }

        private bool PerformClientScreenOptions(enClientScreenOptions option)
        {
            switch(option)
            {
                case enClientScreenOptions.eDeposit :
                {
                    ShowDepositScreen();
                    return true; 
                }
                case enClientScreenOptions.eWithdraw :
                {
                    ShowWithdrawScreen();
                    return true; 
                }
                case enClientScreenOptions.eCheckBalance :
                {
                    ShowCheckBalanceScreen();
                    return true; 
                }
                case enClientScreenOptions.eTransactionHistory :
                {
                    ShowTransactionHistoryScreen();
                    return true; 
                }
                case enClientScreenOptions.eLogout :
                {
                    return false;
                }
            }
            return true;
        }

        public void ShowClientMenu()
        {
            do
            {
                DrawHeader("** Client Menu Screen **");
                Console.WriteLine("\t[1] Deposit.");
                Console.WriteLine("\t[2] Withdraw.");
                Console.WriteLine("\t[3] Check Balance.");
                Console.WriteLine("\t[4] Transaction History.");
                Console.WriteLine("\t[0] Logout.");
            }
            while(PerformClientScreenOptions((enClientScreenOptions)ReadMenuOption()));
        }



    }
}