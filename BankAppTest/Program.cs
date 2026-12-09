using System;
using BankLibrary; 

namespace BankAppTest
{
    class Program
    {
        static void Main(string[] args)
        {
            var factory = new AccountFactory();

            int id1 = factory.CreateAccount();
            int id2 = factory.CreateAccount(1000m);
            int id3 = factory.CreateAccount(500, 250.50m);

            Console.WriteLine($"Созданы счета с номерами: {id1}, {id2}, {id3}");
            factory.ShowAllAccounts();

            Console.WriteLine($"\nЗакрываем счёт №{id2}...");
            factory.CloseAccount(id2);

            factory.ShowAllAccounts();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
