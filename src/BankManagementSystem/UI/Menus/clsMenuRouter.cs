using System;
using BankManagementSystem.Models;
using BankManagementSystem.Services;



namespace BankManagementSystem.UI.Menus
{
    public class clsMenuRouter : clsScreen
    {
        
        private readonly clsBankService _bank;
        public clsMenuRouter(clsBankService bank)
        {
            _bank = bank;
        }


        public void Route(clsUser user)
        {
           switch(user.Role)
            {
                case ( Enums.enUserRole.eAdmin) :
                {
                    clsAdminMenu adminMenu = new clsAdminMenu(_bank);
                    adminMenu.ShowAdminMenu();
                    break;
                }
                case (Enums.enUserRole.eEmployee) :
                {
                   clsEmployeeMenu employeeMenu = new clsEmployeeMenu(_bank);
                   employeeMenu.ShowEmployeeMenu();
                    break;
                }
                case (Enums.enUserRole.eClient) :
                {
                    clsClientMenu clientMenu = new clsClientMenu(_bank);
                    clientMenu.ShowClientMenu();
                    break;
                }
            }
        }
    }
}