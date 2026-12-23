using System;

namespace BankManagementSystem.Models
{
    public class clsEmployee : clsPerson
    {
        public clsEmployee(string firstName, string lastName,
                string email, string phoneNumber) : base (firstName, lastName, email, phoneNumber)
        {
            
        }
        
    }
}