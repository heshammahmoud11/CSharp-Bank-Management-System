using System;
using BankManagementSystem.Enums;


namespace BankManagementSystem.Models
{
    public class clsUser
    {
// ----------------- Properties -----------------------
        private const int MinPasswordLength = 6;
        public string UserName {get;}
        public string Password{get; private set;}
        public enUserRole Role{get;}
        public string LinkId{get;}
        public enPermissions Permissions{get; private set;}
        public bool MustChangePassword{get; private set;}

// ----------------- Constructor -----------------------

        public clsUser(string username, string password, enUserRole role, string linkId, enPermissions permissions, bool mustChangePassword)
        {
            UserName = username;
            Password = password; 
            Role = role;
            LinkId  = linkId;
            Permissions = permissions; 
            MustChangePassword = mustChangePassword;
        }

// ----------------- Behavior -----------------------
        public bool ChangePassword(string newPassword)
        {
            if(string.IsNullOrWhiteSpace(newPassword))
                return false;

            //  Check the password Length
            if(newPassword.Length < MinPasswordLength)
                return false;
            
            // check if same as old
            if(newPassword == this.Password)
                return false;
            
            // Save the New Password
            this.Password = newPassword;

            // Must Change = Off
            MustChangePassword = false;
            return true;

        }

        public bool HasPermission(enPermissions permission)
        {
            return (Permissions & permission) == permission ;
        }
    }
}