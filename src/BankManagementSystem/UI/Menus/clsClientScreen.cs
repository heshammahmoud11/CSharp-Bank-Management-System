using System;
using BankManagementSystem.Services;
using BankManagementSystem.UI.Screens.Client;



namespace BankManagementSystem.UI.Menus
{
    public class clsClientScreen : clsScreen
    {
        private readonly clsBankService _bank;
        public clsClientScreen (clsBankService bank)
        {
            _bank = bank;
        }
        private enum enClientScreenOptions
        {
            eDeposit = 1, eWithdraw = 2, eCheckBalance = 3,
            eTransactionHistory = 4, eBack2MainMenu = 0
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
           clsDepositScreen deposit = new clsDepositScreen(_bank);
           deposit.ShowDepositScreen();
        }
        private void ShowWithdrawScreen()
        {
           // Logic   
           clsWithdrawScreen withdraw = new clsWithdrawScreen(_bank);
           withdraw.ShowWithdrawScreen();
            
        }
        private void ShowCheckBalanceScreen()
        {
           // Logic   
           clsCheckBalanceScreen checkBalance =  new clsCheckBalanceScreen(_bank);
           checkBalance.ShowCheckBalanceScreen();
            
        }
        private void ShowTransactionHistoryScreen()
        {
           // Logic   
           clsTransactionsScreen transaction = new clsTransactionsScreen(_bank);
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
                case enClientScreenOptions.eBack2MainMenu :
                {
                    return false;
                }
            }
            return true;
        }

        public void ShowClientScreen()
        {
            do
            {
                clsScreen.DrawHeader("** Client Screen **");
                Console.WriteLine("[1] Deposit.");
                Console.WriteLine("[2] Withdraw.");
                Console.WriteLine("[3] Check Balance.");
                Console.WriteLine("[4] Transaction History.");
                Console.WriteLine("[0] Back to Main Menu.");
            }
            while(PerformClientScreenOptions((enClientScreenOptions)ReadMenuOption()));
        }



    }
}