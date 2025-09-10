using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem
{
    internal interface IBankAccount
    {
        public void Deposit(Double ammount);
        public void Withdraw(Double amount);

        public Double CheckBalance();

    }
}
