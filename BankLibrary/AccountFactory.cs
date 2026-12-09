using System;
using System.Collections;

namespace BankLibrary
{
    public class AccountFactory
    {
        private Hashtable _accounts = new Hashtable();

        public int CreateAccount()
        {
            var account = new BankAccount();
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public int CreateAccount(decimal initialBalance)
        {
            var account = new BankAccount(initialBalance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public int CreateAccount(int customNumber, decimal initialBalance)
        {
            var account = new BankAccount(customNumber, initialBalance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public bool CloseAccount(int accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                _accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        public void ShowAllAccounts()
        {
            Console.WriteLine($"\nВсего счетов в фабрике: {_accounts.Count}");
            foreach (DictionaryEntry entry in _accounts)
            {
                Console.WriteLine($"  {entry.Value}");
            }
        }
    }
}