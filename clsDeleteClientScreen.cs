using System;


namespace BankManagementSystem
{
    public class clsDeleteClientScreen  : clsScreen
    {
        private readonly clsBankService _bank;

        public clsDeleteClientScreen(clsBankService bank)
        {
            _bank = bank;
        }


        private static void  ShowResultMessage(clsBankService.enClientOperationResult result, string accountNumber)
        {
            switch(result)
            {
                case clsBankService.enClientOperationResult.eSuccess :
                {
                    Console.WriteLine("Client Deleted Successfully.");
                    break;  
                }
                case clsBankService.enClientOperationResult.eNotFound :
                {
                    Console.WriteLine("Client Not Found.");
                    break;  
                }
                case clsBankService.enClientOperationResult.eSavedFailed :
                {
                    Console.WriteLine("Save Failed!.");
                    break;  
                }
            }
        }

        public void ShowDeleteClientScreen()
        {
            DrawHeader("*** Delete Client Screen ***"); 

            clsClient? client = ReadExistingClient(_bank);

            if(client == null)
            {
                Pause();
                return;
            }

            ShowClientCard(client);
            bool confirmDelete = clsInputReader.ReadYesNo("\nDo You want to Delete This Client?");
            if(!confirmDelete)
            {
                Console.WriteLine("Client Was NOT Deleted.");
                Pause();
                return;
            }

            clsBankService.enClientOperationResult result = _bank.DeleteClient(client.AccountNumber);
            ShowResultMessage(result, client.AccountNumber);
            Pause();
        }
        
    }
}