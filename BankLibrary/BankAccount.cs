using System;

namespace BankLibrary 
{
    public class BankAccount
    {
        private static int _nextId = 1;
        public int Number { get; }
        public decimal Balance { get; private set; }

        internal BankAccount()
        {
            Number = _nextId++;
            Balance = 0;
        }

        internal BankAccount(decimal initialBalance)
        {
            Number = _nextId++;
            Balance = initialBalance;
        }

        internal BankAccount(int customNumber, decimal initialBalance)
        {
            Number = customNumber;
            Balance = initialBalance;
            if (customNumber >= _nextId) _nextId = customNumber + 1;
        }

        public override string ToString()
        {
            return $"Счёт №{Number}, Баланс: {Balance}";
        }
    }
}