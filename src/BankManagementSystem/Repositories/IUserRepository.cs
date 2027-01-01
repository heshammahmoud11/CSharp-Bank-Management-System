using BankManagementSystem.Models;

namespace BankManagementSystem.Repositories
{
    public interface IUserRepository
    {
        clsUser? Find(string userName);
        bool Update(clsUser user);
        bool Add(clsUser user);

    }
}