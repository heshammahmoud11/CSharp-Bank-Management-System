using System;
using BankManagementSystem.Services;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;

namespace BankManagementSystem.UI.Screens.Client
{
    public class clsTransactionsScreen : clsScreen
    {
        private readonly clsBankService _bank;
        public clsTransactionsScreen (clsBankService bank)
        {
            _bank = bank;
        }

        private string GetTransactionTypeText(enTransactionType type) 
        {
            if(type == enTransactionType.eDeposit)
            {
                return "Deposit";
            }
            else if(type == enTransactionType.eWithdraw)
            {
                 return "Withdraw";   
            }
            else 
                 return "Unkown";
        }

        private void PrintTransactionRecord(clsTransaction transaction)
        {
            Console.WriteLine($"{transaction.AccountNumber, -15} | {GetTransactionTypeText(transaction.TransactionType), -16} | {transaction.Amount, -12:N2} | {transaction.BalanceAfter, -15:N2} | {transaction.Date, -22}");

        }

        private void PrintTableHeader()
        {
           Console.WriteLine($"{"Account Number", -15} | {"Transaction Type", -16} | {"Amount", -12} | {"Balance After", -15} | {"Date & Time", -22}");
        }


        public void ShowTransactoinHistoryScreen()
        {
            DrawHeader("*** Transactoins History ***");

            clsClient? client = ReadExistingClient(_bank);

            if(client == null)
            {
                Pause();
                return;
            }
            IReadOnlyList<clsTransaction> transaction = _bank.GetTransactionHistory(client.AccountNumber);
            
            if(transaction.Count == 0)
            {
                Console.WriteLine("\nNo Transactions Exist");
                Pause();
                return;
            }
            
            PrintTableHeader();

            DrawLine(100);

            foreach(clsTransaction t in transaction)
            {
                PrintTransactionRecord(t);
            }
            DrawLine(100);
            
            Pause();

            


        }


        
    }
}