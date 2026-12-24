
using BankManagementSystem.Models;


namespace BankManagementSystem.Repositories
{
    public interface IClientRepository
    {
        IReadOnlyList<clsClient> GetAll();
        clsClient? Find(string accountNumber);
        bool Add(clsClient client);
        bool Update(clsClient client);
        bool Delete(string accountNumber);

    }
}