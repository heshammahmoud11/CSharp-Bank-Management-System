using BankManagementSystem.Models;


namespace BankManagementSystem.Repositories
{ 
    public interface ITransactionRepository
    {
        bool Add(clsTransaction transaction);
        IReadOnlyList<clsTransaction> GetHistory(string accountNumber); 
    }
}