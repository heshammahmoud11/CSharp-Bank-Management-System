using System;


namespace BankManagementSystem
{    
    public enum enOperationResults
    {
        Success,
        InvalidAmount,
        InsufficientBalance
    }
    public class clsClient : clsPerson
    {
        public decimal Balance { get; private set; }
        public string AccountNumber{get;}

        public clsClient(string accountNumber, string firstName, string lastName,
                         string email, string phoneNumber, decimal balance = 0) : base(firstName, lastName, email, phoneNumber)
        {
            AccountNumber = accountNumber;
            Balance = balance;
        }

    
        // Methods




        public enOperationResults Deposit(decimal amount)
        {
            if(amount <= 0)
            {
                return enOperationResults.InvalidAmount;
            }
            
            Balance += amount;
            return enOperationResults.Success;
            
        }
        public enOperationResults Withdraw(decimal amount)
        {
            if(amount <= 0)
                return enOperationResults.InvalidAmount;
            
            if(amount > Balance)
                return enOperationResults.InsufficientBalance;

            Balance -= amount;
            return enOperationResults.Success;

        }


    }
}