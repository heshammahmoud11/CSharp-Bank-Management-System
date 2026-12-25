using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using BankManagementSystem.Models;
using BankManagementSystem.Enums;
using BankManagementSystem.Repositories;


namespace BankManagementSystem.Services
{
    public class clsBankService
    {

        private readonly string _TransactionFilePath = Path.Combine(AppContext.BaseDirectory, "Data", "Transactions.txt");

        private const string seperator = "#//#";

        private readonly IClientRepository _clients;

       // constructor -> Fils the list(_clients) with clients data stored on disk (file.txt)
        public clsBankService(IClientRepository clients)
        {
            _clients = clients;
        }

        public int SkippedLine
        {
            get
            {
                return _clients.SkippedLine;
            }
        }
       // ================== File Operations ==================

       // 1- Reading From File

        private static clsTransaction? ConvertStringLine2TransactionObj(string line)
        {
            string[] Fields = line.Split(seperator);

            if(Fields.Length != 5)
            {
                return null;
            }

            if(!Enum.TryParse<enTransactionType>(Fields[1], out enTransactionType TransType))
            {
                return null;
            }
            if(!decimal.TryParse(Fields[2],NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
            {
                return null;
            }

            if(!decimal.TryParse(Fields[3],NumberStyles.Number, CultureInfo.InvariantCulture, out decimal balance))
            {
                return null;
            }

            if(!DateTime.TryParse(Fields[4],CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return null;
            }

            return new clsTransaction
            (
                accountNumber  : Fields[0],
                transactionType: TransType,
                amount         : amount,
                balanceAfter   : balance,
                dt             : date
            );
        }


        // 2- Writing in the File


        private static string ConvertTransactionObj2String(clsTransaction transaction)
        {
            return string.Join(seperator,
            transaction.AccountNumber,
            transaction.TransactionType,
            transaction.Amount.ToString(CultureInfo.InvariantCulture),
            transaction.BalanceAfter.ToString(CultureInfo.InvariantCulture),
            transaction.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            );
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
            {
                if(string.IsNullOrWhiteSpace(input)) return false;
                if(input.Contains(seperator)) return false;
            }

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
            
            
            // Update the clients List (Ram Memory)
            if(!_clients.Add(client))
                return enClientOperationResult.eSavedFailed; 
            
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
            RecordTransaction(trans);
            
            return enClientOperationResult.eSuccess; 
        }

        public enClientOperationResult PeformWithdraw(string accountNumber, decimal amount)
        {
            clsClient? client = FindClient(accountNumber);

            if(client == null)
            {
                return enClientOperationResult.eNotFound;
            }

            enOperationResults withdrawResult = client.Withdraw(amount);

            if(withdrawResult == enOperationResults.InsufficientBalance)
            {
                return enClientOperationResult.eInsufficientBalance;
            }
            if(withdrawResult == enOperationResults.InvalidAmount)
            {
                return enClientOperationResult.eInvalidData;
            }


            if(!_clients.Update(client))
            {
                client.Deposit(amount);
                return enClientOperationResult.eSavedFailed;
            }

            // Record Transaction
            clsTransaction trans = new clsTransaction(client.AccountNumber,enTransactionType.eWithdraw, amount, client.Balance, DateTime.Now);
            RecordTransaction(trans);
            
            return enClientOperationResult.eSuccess;
        }

        // -------- Transaction Logic --------------

        // 1- Record The Transaction Operatoins (write)

        private bool RecordTransaction(clsTransaction transaction)
        {
            try
            {     
                using(StreamWriter myFile = new StreamWriter(_TransactionFilePath, append: true))
                {
                    myFile.WriteLine(ConvertTransactionObj2String(transaction));
                    return true;
                }
            }
            catch(IOException)
            {
                return false;
            }
            catch(UnauthorizedAccessException)
            {
                return false;
            }
        }

        public IReadOnlyList<clsTransaction> GetTransactionHistory(string accountNumber)
        {
            List<clsTransaction> Transactions = new List<clsTransaction>();

            if(!File.Exists(_TransactionFilePath) || string.IsNullOrWhiteSpace(accountNumber))
                return Transactions;
            
            string target = accountNumber.Trim();

            using(StreamReader myFile = new StreamReader(_TransactionFilePath))
            {
                string? line; 

                while((line = myFile.ReadLine() ) != null)
                {
                    if(string.IsNullOrWhiteSpace(line)) 
                      continue;

                    clsTransaction? tran  = ConvertStringLine2TransactionObj(line);
                    if(tran == null)
                    {
                        continue;
                    }
                    if(string.Equals(tran.AccountNumber, target, StringComparison.OrdinalIgnoreCase))
                        Transactions.Add(tran);
                    
                }
            }

            return Transactions;
        }


        
    }
}