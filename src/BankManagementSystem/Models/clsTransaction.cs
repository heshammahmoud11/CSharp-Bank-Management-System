using System;

namespace BankManagementSystem.Models
{
    public enum enTransactionType
    {
        eDeposit = 1, eWithdraw = 2
    }

    public class clsTransaction
    {
        // properities
        public string AccountNumber{get;}
        public enTransactionType TransactionType{get;}
        public decimal Amount {get;}
        public decimal BalanceAfter{get;}
        public DateTime Date {get;}

        public clsTransaction(string accountNumber, enTransactionType transactionType, decimal amount, decimal balanceAfter, DateTime dt)
        {
            AccountNumber = accountNumber;
            TransactionType = transactionType;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Date = dt;
        }
    }

}