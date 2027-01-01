using System;
using System.Collections.Generic;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;
using BankManagementSystem.Repositories;
 


namespace BankManagementSystem.Services
{
    public class clsBankService
    {
        // ----- Connect with Repository Layer ------
        private readonly IClientRepository _clients;
        private readonly ITransactionRepository _transactions;
        private readonly IUserRepository _users;
       // Constructor injection -> Relation between Service layer & Repository Layer 
        public clsBankService(IClientRepository clients, ITransactionRepository transactions, IUserRepository users)
        {
            _clients = clients;
            _transactions = transactions;
            _users = users;
        }
        public int SkippedLine
        {
            get {return _clients.SkippedLine;}
        }

        // ================ Business Logic Operations =====================
        public bool IsClientExists(string accountNumber)
        {
            clsClient? client  = FindClient(accountNumber);
            if(client != null) return true;
            else return false;

            // return FindClient(accountNumber) != null;
         }
        public clsClient? FindClient(string accountNumber)
        {
           clsClient? client = _clients.Find(accountNumber);
            return client;
        }

        private static bool IsValidClientData(clsClient client)
        {
            string[] fields = {client.AccountNumber, client.FirstName, client.LastName,
                               client.Email, client.PhoneNumber};
            
            foreach(string input in fields)
                if(string.IsNullOrWhiteSpace(input)) return false;

            return client.Balance >= 0;
        }
        public IReadOnlyList<clsClient> GetAllClients()
        {
            return _clients.GetAll();
        }
        public enClientOperationResult AddNewClient(clsClient client)
        {
            if(client == null || !IsValidClientData(client))
                return enClientOperationResult.eInvalidData;
            
            if(IsClientExists(client.AccountNumber))
                return enClientOperationResult.eAlreadyExists;
            
            
            // Update the clients List in Ram & File
            if(!_clients.Add(client))
            {            
                return enClientOperationResult.eSavedFailed; 
            }

            clsUser newLogin = new clsUser(username : client.AccountNumber, password : "temp123", role : enUserRole.eClient, linkId: client.AccountNumber, permissions : enPermissions.eNone, mustChangePassword: true);

            if(!_users.Add(newLogin))
            {
                _clients.Delete(client.AccountNumber);
                return enClientOperationResult.eSavedFailed;
            }
            
            return enClientOperationResult.eSuccess;
            
        }
        public enClientOperationResult DeleteClient(string accountNumber)
        {
            clsClient? client = FindClient(accountNumber);

            if(client == null)
                return enClientOperationResult.eNotFound;

            if(!_clients.Delete(accountNumber))
                return enClientOperationResult.eSavedFailed;
            
            // Changes Updated
            return enClientOperationResult.eSuccess;
        }
        public enClientOperationResult UpdateClientInfo(string accountNumber, clsClient? NewClient)
        {
            clsClient? OldClient = FindClient(accountNumber); 
            if(OldClient == null)
                return enClientOperationResult.eNotFound;

            if(NewClient == null)
                return enClientOperationResult.eInvalidData;
            
            // Final Client 
            clsClient FinalClient = new clsClient(
                OldClient.AccountNumber, 
                NewClient.FirstName, 
                NewClient.LastName, 
                NewClient.Email, 
                NewClient.PhoneNumber, 
                OldClient.Balance);
            
            if(!IsValidClientData(FinalClient))
                return enClientOperationResult.eInvalidData;

            if(!_clients.Update(FinalClient))
            {
                return enClientOperationResult.eSavedFailed;
            }
            return enClientOperationResult.eSuccess;
        }

        public enClientOperationResult PerformDeposit(string accountNumber, decimal amount)
        {
            clsClient? client =  FindClient(accountNumber);

           if(client == null) return enClientOperationResult.eNotFound;
            
           enOperationResults result =  client.Deposit(amount);

           if(result == enOperationResults.InsufficientBalance)
                return enClientOperationResult.eInsufficientBalance;

            if(result == enOperationResults.InvalidAmount)
                return enClientOperationResult.eInvalidData;


            if(!_clients.Update(client))
            {
                client.Withdraw(amount);
                return enClientOperationResult.eSavedFailed; 
            }

            // Record Transaction
            clsTransaction trans = new clsTransaction(client.AccountNumber,enTransactionType.eDeposit, amount, client.Balance, DateTime.Now);
            _transactions.Add(trans);
            
            return enClientOperationResult.eSuccess; 
        }

        public enClientOperationResult PeformWithdraw(string accountNumber, decimal amount)
        {
            clsClient? client = FindClient(accountNumber);

            if(client == null) 
                return enClientOperationResult.eNotFound;
            
            enOperationResults withdrawResult = client.Withdraw(amount);

            if(withdrawResult == enOperationResults.InsufficientBalance)
                return enClientOperationResult.eInsufficientBalance;
            
            if(withdrawResult == enOperationResults.InvalidAmount)
                return enClientOperationResult.eInvalidData;

            if(!_clients.Update(client))
            {
                client.Deposit(amount);
                return enClientOperationResult.eSavedFailed;
            }

            // Record Transaction
            clsTransaction trans = new clsTransaction(client.AccountNumber, enTransactionType.eWithdraw, amount, client.Balance, DateTime.Now);
            _transactions.Add(trans);  

            return enClientOperationResult.eSuccess;
        }

        // -------- Transaction Logic --------------
        public IReadOnlyList<clsTransaction> GetTransactionHistory(string accountNumber)
        {
            return _transactions.GetHistory(accountNumber);
        }


        
    }
}