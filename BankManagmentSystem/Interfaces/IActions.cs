using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagmentSystem.Interfaces
{
    public interface IActions
    {
        bool Transfer(Guid Source, int amount, Guid DestinationId);
        bool Deposit(int amount);

        bool Withdrawal( int amount);




    }
}
