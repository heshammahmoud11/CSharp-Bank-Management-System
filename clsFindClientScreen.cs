using System;

namespace  BankManagementSystem
{
    public  class clsFindClientScreen : clsScreen
    {
        private readonly clsBankService _bank;

        public clsFindClientScreen(clsBankService bank)
        {
            _bank = bank;
        }


        public void ShowFindClientScreen()
        {
            DrawHeader("*** Find Client Screen ***");

             clsClient? client ;
             bool result = false;

            do
            {
                string accountNumber = clsInputReader.ReadText("Enter The Account Number : ");
                client = _bank.FindClient(accountNumber);

                if(client == null)
                {
                    Console.WriteLine($"\nAccount Number [{accountNumber}] Not Found.");
                    result = clsInputReader.ReadYesNo("\nDo You wanna Enter another Account Number? ");
                }

            }while(client == null && result);

            if(client == null)
            {
                Pause();
                return;
            }
            Console.WriteLine("\nThe Client is Found.");
            ShowClientCard(client);
            Pause();
        }
    }
}