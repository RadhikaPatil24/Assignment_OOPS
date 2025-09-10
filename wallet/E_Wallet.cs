using System.Text;
using wallet;

internal class E_Wallet
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Wallet myWallet = new Wallet();

        myWallet.AddMoney(2000);      // add ₹2000
        myWallet.Pay(1500);           // pay ₹1500 → ok
        myWallet.Pay(700);            // pay ₹700 → insufficient
        myWallet.AddMoney(-100);      // invalid
        myWallet.AddMoney(200000);    // invalid
        myWallet.Pay(-50);
    }
}