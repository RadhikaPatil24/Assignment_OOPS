using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transaction
{
    class BankAccount
    {
        private int balance;
        private Stack<(string Type, int Amount)> transactionStack;

        public BankAccount()
        {
            balance = 0;
            transactionStack = new Stack<(string, int)>();
        }

        public void Deposit(int amount)
        {
            balance += amount;
            transactionStack.Push(("Deposit", amount));
           
        }

        public void Withdraw(int amount)
        {
            if (amount > balance)
            {
                Console.WriteLine($"Cannot withdraw ₹{amount}. Insufficient balance.");
                return;
            }

            balance -= amount;
            transactionStack.Push(("Withdraw", amount));
           
        }

        public void Undo()
        {
            if (transactionStack.Count == 0)
            {
                Console.WriteLine("No transaction to undo.");
                return;
            }

            var lastTransaction = transactionStack.Pop();

            if (lastTransaction.Type == "Deposit")
            {
                balance -= lastTransaction.Amount;
            }
            else if (lastTransaction.Type == "Withdraw")
            {
                balance += lastTransaction.Amount;
            }
            
        }

        public int GetBalance()
        {
            return balance;
        }
    }
}
