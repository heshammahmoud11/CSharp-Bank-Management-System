using System;



namespace BankManagementSystem
{
    public abstract class clsScreen
    {
        private const int Width = 40;
        private const string AppName = "Bank Management System";
        private static string CenterTxt(string txt)
        {
            return txt.PadLeft((Width + txt.Length) / 2);
        }
        protected static void DrawHeader(string title)
        {
            Console.Clear();
            
            Console.WriteLine(new string('=', Width));
            Console.WriteLine(CenterTxt(AppName));
            Console.WriteLine(new string('=', Width));
            Console.WriteLine(CenterTxt(title));
            Console.WriteLine(); // new line
        }

        protected static void DrawLine(int width, char str = '-')
        {
            Console.WriteLine(new string(str, width));
        }

        protected static void ShowClientCard(clsClient client)
        {
            Console.WriteLine();
            Console.WriteLine("--------- Client Summary ---------");
            Console.WriteLine($"Account Number : {client.AccountNumber}");
            Console.WriteLine($"Full Name      : {client.FirstName} {client.LastName}");
            Console.WriteLine($"Email          : {client.Email}");
            Console.WriteLine($"Phone Number   : {client.PhoneNumber}");
            Console.WriteLine($"Balance        : {client.Balance:N2}");
            Console.WriteLine("----------------------------------");
        }

        protected static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any Key to go Back."); 
            Console.ReadKey(true);
        }
    }
}