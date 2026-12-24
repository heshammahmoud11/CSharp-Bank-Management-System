using System; 

namespace BankManagementSystem.Enums
{
        public enum enClientOperationResult
        {
            eSuccess = 1, eInvalidData = 2,
            eAlreadyExists = 3, eNotFound = 4, 
            eSavedFailed = 5, eInsufficientBalance = 6
        }
}