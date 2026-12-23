using System;


namespace BankManagementSystem.Screens
{
    public class clsInputReader
    {
        public static string ReadText(string question)
        {
            while(true)
            {
                Console.Write(question);
                string? accNum = Console.ReadLine();

                if(string.IsNullOrWhiteSpace(accNum))
                {
                    Console.WriteLine("This Field Can't be empty, please try again");
                    continue;
                }
                return accNum.Trim();
            }
        }
        public static bool ReadYesNo(string question)
        {
            while(true)
            {
                Console.WriteLine($"{question} [Y/N]");
                string ? input = Console.ReadLine()?.Trim();

                if(string.Equals(input, "Y", StringComparison.OrdinalIgnoreCase)) return true;
                if(string.Equals(input, "N", StringComparison.OrdinalIgnoreCase)) return false;

                Console.WriteLine("Please Enter Y or N");
            }
        }
        public static decimal ReadDecimal(string question)
        {
            while(true)
            {
                Console.Write(question);
                string? input = Console.ReadLine();

                if(decimal.TryParse(input, out decimal balance) && balance >= 0)
                {
                    return balance;
                }
                Console.WriteLine("Please, Enter a valid Amount.(0 or more)");
            }
        }

    }
}