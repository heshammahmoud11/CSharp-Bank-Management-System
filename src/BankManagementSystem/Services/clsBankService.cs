using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

using BankManagementSystem.Models;


namespace BankManagementSystem.Services
{
    public class clsBankService
    {
        const string seperator = "#//#";
        private readonly string _clientFilePath = @"/home/hesham/C# - Projects/Bank-Management-System-V1.0/Clients.txt"; 
        private readonly string _TransactionFilePath = @"/home/hesham/C# - Projects/Bank-Management-System-V1.0/Transactions.txt";
        private readonly List<clsClient> _clients;

        public enum enClientOperationResult
        {
            eSuccess = 1, eInvalidData = 2,
            eAlreadyExists = 3, eNotFound = 4, 
            eSavedFailed = 5, eInsufficientBalance = 6
        }

       // constructor -> Fils the list(_clients) with clients data stored on disk (file.txt)
        public clsBankService()
        {
            _clients = LoadAllClientsFromFile();
        }
       // ================== File Operations ==================

       // 1- Reading From File
        private static clsClient ConvertLine2ClientObject(string line)
        {
            string[] Fields = line.Split(seperator);

            // return an object as a constructor
            return new clsClient
            (
                accountNumber: Fields[0],
                firstName :    Fields[1],
                lastName :     Fields[2],
                email :        Fields[3],
                phoneNumber :  Fields[4],
                balance :      decimal.Parse(Fields[5], CultureInfo.InvariantCulture)
            );
           
        }

        private static clsTransaction ConvertStringLine2TransactionObj(string line)
        {
            string[] Fields = line.Split(seperator);

            return new clsTransaction
            (
                accountNumber  : Fields[0],
                transactionType: Enum.Parse<enTransactionType>(Fields[1]),
                amount         : decimal.Parse(Fields[2], CultureInfo.InvariantCulture),
                balanceAfter   : decimal.Parse(Fields[3], CultureInfo.InvariantCulture),
                dt             : DateTime.Parse(Fields[4],CultureInfo.InvariantCulture) 
            );
        }

        private List<clsClient> LoadAllClientsFromFile()
        {
            List<clsClient> ClientsData = new List<clsClient>();
             
            // check if the file Exist or not
            if(!File.Exists(_clientFilePath)) return ClientsData;
            
            // 'Using' Closes the file automatically
            using (StreamReader myFile = new StreamReader(_clientFilePath))
            {
                string? line;

                while((line = myFile.ReadLine()) != null)
                {
                    // skip blank lines
                    if(string.IsNullOrWhiteSpace(line))
                       continue;
                    ClientsData.Add(ConvertLine2ClientObject(line));
                }

            }

            return ClientsData;
            
        }
       
        // 2- Writing in the File

        private static string ConvertClientObjectToString(clsClient client)
        {
            return 
            string.Join(seperator, 
                        client.AccountNumber,
                        client.FirstName,
                        client.LastName,
                        client.Email,
                        client.PhoneNumber,
                        client.Balance.ToString(CultureInfo.InvariantCulture));
        }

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

        private bool SaveClientDataInFile()
        {
            try
            {        
                using(StreamWriter myFile = new StreamWriter(_clientFilePath, append : false))
                {
                    foreach (clsClient c in _clients)
                    {
                        myFile.WriteLine(ConvertClientObjectToString(c));
                    }
                    return true;
                }
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false; 
            }
        }

        private bool SaveOneLine2File(clsClient client)
        {
            try
            {          
                using (StreamWriter myFile = new StreamWriter(_clientFilePath, append: true))
                {
                    myFile.WriteLine(ConvertClientObjectToString(client));
                }
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch(UnauthorizedAccessException)
            {
                return false;
            }
           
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
           string SearchAccountNumber = accountNumber.Trim();

           foreach(clsClient c in _clients)
            {
                if(string.Equals(c.AccountNumber, SearchAccountNumber, StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }
            }
            return null;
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
            return _clients.AsReadOnly();
        }
        public enClientOperationResult AddNewClient(clsClient client)
        {
            if(client == null || !IsValidClientData(client))
                return enClientOperationResult.eInvalidData;
            
            if(IsClientExists(client.AccountNumber))
                return enClientOperationResult.eAlreadyExists;
            
            // Save the client info in the client.txt
            if(!SaveOneLine2File(client))
                return enClientOperationResult.eSavedFailed;
            
            // Update the clients List (Ram Memory)
            _clients.Add(client);
            return enClientOperationResult.eSuccess;
            
        }
        public enClientOperationResult DeleteClient(string accountNumber)
        {
            clsClient? client = FindClient(accountNumber);

            if(client == null)
            {
                return enClientOperationResult.eNotFound;
            }

            // remove Client From Ram First
            int ClientIndex = _clients.IndexOf(client);
            _clients.Remove(client); 

            bool Saved = SaveClientDataInFile();

            if(!Saved)
            {
                _clients.Insert(ClientIndex, client); // Undo, return 2 same position
                return enClientOperationResult.eSavedFailed;
            }
            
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

            //Update the info in the Ram(clients list)
            int OldClientIndex = _clients.IndexOf(OldClient);
            _clients[OldClientIndex] = FinalClient;

            // Update the info in file
            if(!SaveClientDataInFile())
            {
                _clients[OldClientIndex] = OldClient; // Undo
                return enClientOperationResult.eSavedFailed;
            }
            return enClientOperationResult.eSuccess;
        }


        public enClientOperationResult PerformDeposit(string accountNumber, decimal amount)
        {
            clsClient? client =  FindClient(accountNumber);

           if(client == null) return enClientOperationResult.eNotFound;
            

           clsClient.enOperationResults result =  client.Deposit(amount);

           if(result == clsClient.enOperationResults.InsufficientBalance)
                return enClientOperationResult.eInsufficientBalance;

            if(result == clsClient.enOperationResults.InvalidAmount)
                return enClientOperationResult.eInvalidData;


            if(!SaveClientDataInFile())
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

            clsClient.enOperationResults withdrawResult = client.Withdraw(amount);

            if(withdrawResult == clsClient.enOperationResults.InsufficientBalance)
            {
                return enClientOperationResult.eInsufficientBalance;
            }
            if(withdrawResult == clsClient.enOperationResults.InvalidAmount)
            {
                return enClientOperationResult.eInvalidData;
            }


            if(!SaveClientDataInFile())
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

                    clsTransaction tran  = ConvertStringLine2TransactionObj(line);
                    if(string.Equals(tran.AccountNumber, target, StringComparison.OrdinalIgnoreCase))
                       Transactions.Add(tran);
                    
                }
            }

            return Transactions;
        }


        
    }
}