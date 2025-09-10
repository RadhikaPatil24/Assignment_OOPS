using BankingSystem;
using System.Text;

internal class BankingApplication
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        IBankAccount savings = new SavingsAccount();
        Console.WriteLine("Savings Account:");
        savings.Deposit(-5000);
        savings.Withdraw(1000);// Balance = 4000
        savings.Withdraw(4500);             // Leaves 500 → Should deny

        Console.WriteLine();

        // Current Account scenario
        IBankAccount current = new CurrentAccount();
        Console.WriteLine("Current Account:");
        current.Deposit(2000);
        current.Withdraw(1000);// Balance = 2000
        current.Withdraw(6000);             // Leaves -4000 → Allowed
    }
}