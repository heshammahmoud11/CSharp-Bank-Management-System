
using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;

namespace BankManagementSystem.UI.Screens.Employee{
    public class clsListAllClients : clsScreen
    {
        private const int AccountWidth = 15;
        private const int NameWidth    = 17;
        private const int EmailWidth   = 25;
        private const int PhoneWidth   = 15;
        private const int BalanceWidth = 14;
        private const int TableWidth   = AccountWidth + NameWidth + EmailWidth
                                       + PhoneWidth + BalanceWidth + 4 * 3;
        private readonly clsBankService _bank;
        public clsListAllClients (clsBankService bank)
        {
            _bank = bank;
        }


        private void PrintClientrecord(clsClient client)
        {
            string FullName = $"{client.FirstName} {client.LastName}";

            Console.WriteLine($"{client.AccountNumber, -AccountWidth} | {FullName, -NameWidth} | {client.Email, -EmailWidth} | " +
                              $"{client.PhoneNumber, -PhoneWidth} | {client.Balance, -BalanceWidth:N2}");
        }

        private void PrintTableHeader()
        {
            Console.WriteLine($"{"Account Number",-AccountWidth} | {"FullName", -NameWidth} | " +
                              $"{"Email", -EmailWidth} | {"Phone Number", -PhoneWidth} | {"Balance", -BalanceWidth}");
        }

        public void ShowAllClients()
        {
            clsScreen.DrawHeader("** Clients List Screen **");

            IReadOnlyList<clsClient> clients = _bank.GetAllClients();

            if(clients.Count == 0)
            {
                Console.WriteLine("No Clients Exist.");
                Pause();
                return;
            }


            PrintTableHeader();
            DrawLine(TableWidth);
    
            foreach(clsClient c in clients )
                PrintClientrecord(c);
            
            DrawLine(TableWidth);

            Console.WriteLine($"Number of Clients : {clients.Count}");
            
            Pause();
        }
    }
}