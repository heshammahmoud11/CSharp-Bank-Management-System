using System;
using System.Linq.Expressions;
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

        private string ConvertObj2Line(clsUser user)
        {
            return
            string.Join(seperator,
                    user.UserName,
                    user.Password,
                    user.Role,
                    user.LinkId,
                    (int)user.Permissions,
                    user.MustChangePassword);
                
        }

        private bool SaveAll2File()
        {
            try
            {
                using(StreamWriter myFile = new StreamWriter(_userFilePath, append : false))
                {
                    foreach(clsUser c in _userList)
                    {
                        myFile.WriteLine(ConvertObj2Line(c));
                    }
                    return true;
                }
            }
            catch(IOException)
            {
                return false;
            }
            catch(UnauthorizedAccessException)
            {
                return false;
            }
            
        }
        
        private bool AppendLine(clsUser user)
        {
            try
            {
                using(StreamWriter myFile = new StreamWriter(_userFilePath, append : true))
                {
                    myFile.WriteLine(ConvertObj2Line(user));
                    return true;
                }
            }
            catch(IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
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
        private bool IsContainSeperator(clsUser user)
        {
            string[] fields = 
                  { user.UserName, 
                    user.Password, 
                    user.LinkId,
                    user.Permissions.ToString(), 
                    user.MustChangePassword.ToString()
                    };
            
            foreach(string c in fields)
                if(c.Contains(seperator)) return true;
            
            return false;
        }
        //-------- Implement Interface Promises ---------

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


        public bool Update(clsUser newUser)
        {
            clsUser? oldUser = Find(newUser.UserName);
            if(oldUser == null) return false;

            if(IsContainSeperator(newUser)) return false;

            int OldUserIndex = _userList.IndexOf(oldUser);

            _userList[OldUserIndex] = newUser; 

            if(!SaveAll2File())
            {
                // Undo
                _userList[OldUserIndex] = oldUser;
                return false;
            }
            return true;
        }

        public bool Add(clsUser user)
        {
            if(IsContainSeperator(user)) return false;

            // Save in File
            if(!AppendLine(user))
                return false;
            
            // Save in RAM
            _userList.Add(user);

            return true;

            
        }
    }
}
