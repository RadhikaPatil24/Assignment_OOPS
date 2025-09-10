using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transaction;

class BankingTransactionSystem

{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        BankAccount account = new BankAccount();

        account.Deposit(500);
        account.Withdraw(200);
        Console.WriteLine($"Balance after Withdraw: ₹{account.GetBalance()}");//300

        account.Undo();
        Console.WriteLine($"Balance after Undo: ₹{account.GetBalance()}");//500
    }
}
