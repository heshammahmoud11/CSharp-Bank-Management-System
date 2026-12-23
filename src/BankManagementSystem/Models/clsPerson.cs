using System;
 

namespace BankManagementSystem.Models
{
    public class clsPerson
    {
        // Fields
        private string _firstName = " ";
        private string _lastName = " ";
        private string _email = " ";
        private string _phoneNumber = " ";

        // Constructor
        public clsPerson(string firstName, string lastName, string email, string phoneNumber)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        // Properites

        public string FirstName
        {
            get{return _firstName;}
            set{_firstName = value;}
        }
        public string LastName
        {
            get{return _lastName;}
            set{_lastName = value;}
        }
        public string Email
        {
            get{return _email;}
            set{_email = value;}
        }
        public string PhoneNumber
        {
            get{return _phoneNumber;}
            set{_phoneNumber = value;}
        }

        /*
              github user name :  heshammahmoud11
        */
        
    }
}