using BankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using BankManagementSystem.Enums;
using System.Runtime.InteropServices;


namespace BankManagementSystem.Repositories
{
    public class clsTransactionRepository : ITransactionRepository
    {
        private readonly string _TransactionFilePath = Path.Combine(AppContext.BaseDirectory, "Data", "Transactions.txt");
        private const string seperator = "#//#";
        // ---------------- Private Helpers -------------------
        private static clsTransaction? ConvertLine2Obj(string line)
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
        private static string ConvertObj2Line(clsTransaction transaction)
        {
            return string.Join(seperator,
            transaction.AccountNumber,
            transaction.TransactionType,
            transaction.Amount.ToString(CultureInfo.InvariantCulture),
            transaction.BalanceAfter.ToString(CultureInfo.InvariantCulture),
            transaction.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            );
        }
       
        // --------- Interface Contract Functions -----------
        public bool Add(clsTransaction transaction)
        {
            try
            {     
                using(StreamWriter myFile = new StreamWriter(_TransactionFilePath, append: true))
                {
                    myFile.WriteLine(ConvertObj2Line(transaction));
                    return true;
                }
            }
            catch(IOException) {return false;}
            catch(UnauthorizedAccessException) {return false;}
        }
        public IReadOnlyList<clsTransaction> GetHistory(string accountNumber)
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

                    clsTransaction? tran  = ConvertLine2Obj(line);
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