namespace BankManagmentSystem.Interfaces
{
    public interface  IActions
    {
        bool Transfer(Guid sourceId, int amount, Guid destinationId);
        bool Deposit(Guid accountId, int amount);
        bool Withdrawal(Guid accountId, int amount);
        bool Save(Guid accountId, int amount);
    }
}
