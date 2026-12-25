
using BankManagementSystem.Models;


namespace BankManagementSystem.Repositories
{
    public interface IClientRepository
    {
        public int SkippedLine{get;}
        IReadOnlyList<clsClient> GetAll();
        clsClient? Find(string accountNumber);
        bool Add(clsClient client);
        bool Update(clsClient client);
        bool Delete(string accountNumber);

    }
}