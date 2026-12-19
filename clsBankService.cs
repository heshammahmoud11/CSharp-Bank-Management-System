using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BankManagementSystem
{
    public class clsBankService
    {
        const string seperator = "#//#";
        private readonly string _clientFilePath = @"/home/hesham/C# - Projects/Bank-Management-System-V1.0/Clients.txt"; 
        
        private readonly List<clsClient> _clients;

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

        private void SaveClientDataInFile()
        {
            using(StreamWriter myFile = new StreamWriter(_clientFilePath, append : false))
            {
                foreach (clsClient c in _clients)
                {
                    myFile.WriteLine(ConvertClientObjectToString(c));
                }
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
        public enum enAddNewClientResult
        {
            eSuccess = 1, eInvalidData = 2, 
            eAlreadyExists = 3, eSaveFaild = 4
        }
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
        public enAddNewClientResult AddNewClient(clsClient client)
        {
            if(client == null || !IsValidClientData(client))
                return enAddNewClientResult.eInvalidData;
            
            if(IsClientExists(client.AccountNumber))
                return enAddNewClientResult.eAlreadyExists;
            
            if(!SaveOneLine2File(client))
                return enAddNewClientResult.eSaveFaild;
            
            // Update the clients List (Ram Memory)
            _clients.Add(client);
            return enAddNewClientResult.eSuccess;
            
        }
        public void DeleteClient()
        {
            // Logic
        }
        public void UpdateClientInfo()
        {
            // Logic
        }




        
    }
}