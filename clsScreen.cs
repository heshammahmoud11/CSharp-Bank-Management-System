using System;


namespace BankManagementSystem
{
    public abstract class clsScreen
    {
        private const int Width = 40;
        protected static void DrawHeader(string title)
        {
            Console.Clear();
            Console.WriteLine(new string('=', Width));
            Console.WriteLine(title.PadLeft((Width + title.Length) / 2));
            Console.WriteLine(new string('=', Width));
            Console.WriteLine();
        }
    }
}