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

        protected static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any Key to go Back."); 
            Console.ReadKey(true);
        }
    }
}