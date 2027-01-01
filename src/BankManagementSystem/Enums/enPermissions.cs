using System;

namespace BankManagementSystem.Enums
{
    [Flags]
    public enum enPermissions
    {
        eNone           = 0,
        eListAllClients = 1,
        eAddNewClient   = 2,
        eFindClient     = 4,
        eDeleteClient   = 8,
        eUpdateClient   = 16,
        eAll            = -1
    }
}