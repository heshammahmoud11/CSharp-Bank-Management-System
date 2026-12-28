using System;
using BankManagementSystem.Repositories;
using BankManagementSystem.Models;

namespace BankManagementSystem.Services.Auth
{
    public class clsAuthService
    {
        // constructor Injection -> Attach User-Service with Interface
        private readonly IUserRepository _Users;
        public clsAuthService(IUserRepository Users)
        {
            _Users = Users;
        }

        public clsUser? Login(string userName, string password)
        {

            clsUser? user = _Users.Find(userName);

            if(user == null)
                return null;
        
            if(user.Password != password)
                return null;

            return user;
        }
        

    }
}