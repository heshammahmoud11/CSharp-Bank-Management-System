
using System.Globalization; 
using BankManagementSystem.Models;


namespace BankManagementSystem.Repositories
{
    public class clsClientRepository : IClientRepository
    {

        private readonly string _clientFilePath = Path.Combine(AppContext.BaseDirectory, "Data", "Clients.txt");
        private const string seperator = "#//#";
        private readonly List<clsClient> _clients;
        public int SkippedLine{get; private set;}
        public clsClientRepository()
        {
            _clients = LoadAllFromFile();
        }
    //-------------  Private Helpers  --------------------
        private List<clsClient> LoadAllFromFile()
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

                    clsClient? convertClient = ConvertLine2Object(line);
                    if(convertClient == null)
                    {
                        SkippedLine++;
                        continue;
                    }
                    ClientsData.Add(convertClient);
                }

            }
            return ClientsData;
        }

        private static clsClient? ConvertLine2Object(string line)
        {
            string[] Fields = line.Split(seperator);

            // return an object as a constructor
            if(Fields.Length != 6)
            {
                return null;
            }
            if(!decimal.TryParse(Fields[5], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal balance))
            {
                return null;
            }
            return new clsClient
            (
                accountNumber: Fields[0],
                firstName    : Fields[1],
                lastName     : Fields[2],
                email        : Fields[3],
                phoneNumber  : Fields[4],
                balance      : balance
            );
           
        }
        private static string ConvertObj2Line(clsClient client)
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

        private bool SaveAllToFile()
        {
            try
            {        
                using(StreamWriter myFile = new StreamWriter(_clientFilePath, append : false))
                {
                    foreach (clsClient c in _clients)
                    {
                        myFile.WriteLine(ConvertObj2Line(c));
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

        private bool AppendLine(clsClient client)
        {
            try
            {          
                using (StreamWriter myFile = new StreamWriter(_clientFilePath, append: true))
                {
                    myFile.WriteLine(ConvertObj2Line(client));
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

        private bool IsContainSeperator(clsClient client)
        {
            string[] fields = 
                  { client.AccountNumber, 
                    client.FirstName, 
                    client.LastName,
                    client.Email, 
                    client.PhoneNumber };
            
            foreach(string c in fields)
                if(c.Contains(seperator)) return true;
            
            return false;
        }
        //------ Implement Interface Promises ------
        public IReadOnlyList<clsClient> GetAll()
        {
            return _clients;
        }
        public clsClient? Find(string accountNumber)
        {
           if(string.IsNullOrWhiteSpace(accountNumber))
                return null;

           string targetAccountNumber = accountNumber.Trim();

           foreach(clsClient c in _clients)
            {
                if(string.Equals(c.AccountNumber, targetAccountNumber, StringComparison.OrdinalIgnoreCase))
                    return c;
                
            }
            return null;
        }

        public bool Add(clsClient client)
        {

            if(IsContainSeperator(client)) return false;
            
            // Save in File
            if(!AppendLine(client))
                return false;
            
            // Save in RAM
            _clients.Add(client);
                return true;
        }
        public bool Update(clsClient newClient)
        {
            clsClient? OldClient = Find(newClient.AccountNumber);
            if(OldClient == null)
                return false;

            if(IsContainSeperator(newClient)) return false;

            int OldClientIndex = _clients.IndexOf(OldClient);
            _clients[OldClientIndex] = newClient;
            
            if(!SaveAllToFile())
            {
                _clients[OldClientIndex] = OldClient;  // Undo
                return false; 
            }
            return true;
        }
        public bool Delete(string accountNumber)
        {
            clsClient? client = Find(accountNumber);

            if(client == null) return false;

            int ClientIndex = _clients.IndexOf(client);

            _clients.Remove(client);

            if(!SaveAllToFile())
            {
                _clients.Insert(ClientIndex, client);// undo
                return false;
            }

            return true;
         }

    }
}