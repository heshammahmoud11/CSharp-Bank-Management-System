using System;
using BankManagementSystem.Enums;
using BankManagementSystem.Models;

namespace BankManagementSystem.Repositories
{
    public class clsUserRepository : IUserRepository
    {
        private const string seperator = "#//#";
        private readonly string _userFilePath = Path.Combine(AppContext.BaseDirectory, "Data", "Users.txt");
        
        private readonly List<clsUser> _userList;
        public clsUserRepository()
        {
            _userList = LoadDataFromFile();
        }
        //-------------  Private Helpers  --------------------
        private static clsUser? ConvertLine2Obj(string line)
        {
            string[] Fields = line.Split(seperator);

            if(Fields.Length != 6) return null;

            if(!Enum.TryParse<enUserRole>(Fields[2], out enUserRole userRole) || !Enum.IsDefined(userRole))
               return null;
            
            if(!Enum.TryParse<enPermissions>(Fields[4], out enPermissions userPermission))
               return null;
            
            if(!bool.TryParse(Fields[5], out bool mustChangePassword))
               return null;

            return new clsUser
            ( 
              username           : Fields[0],
              password           : Fields[1],
              role               : userRole ,
              linkId             : Fields[3],
              permissions        : userPermission,
              mustChangePassword : mustChangePassword
            );
        }
        

        private  List<clsUser> LoadDataFromFile()
        {  
            List<clsUser> UserInfo = new List<clsUser>();

                if(!File.Exists(_userFilePath)) 
                    return UserInfo;

                using(StreamReader myFile = new StreamReader(_userFilePath))
                {
                    string? line;


                    while((line = myFile.ReadLine()) != null)
                    {
                        if(string.IsNullOrWhiteSpace(line))
                          continue;
                        
                        clsUser? user = ConvertLine2Obj(line); 

                        if(user == null) continue;
                        UserInfo.Add(user);
                    }
                }

            return UserInfo;
        }
      
        //------ Implement Interface Promises ------

        public clsUser? Find(string userName)
        {
            if(string.IsNullOrWhiteSpace(userName)) return null;

            string target = userName.Trim();

            foreach(clsUser c in _userList)
            {
                if(string.Equals(c.UserName, target, StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return null;  
        }

    }
}
