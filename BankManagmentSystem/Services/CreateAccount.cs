using BankManagmentSystem.Models;
using System;

namespace BankManagmentSystem.Services
{
    public enum AccountType
    {
        Deposit,
        Savings,
        Current
    }
    public class CreateAccount
    {
        public Persons Persons { get; set; }
        public Accounts Accounts { get; set; }
        public CreateAccount(string name, string lastname, string email, int Budget, AccountType type)
        {

            Persons = new Persons()
            {
                PersonId = Guid.NewGuid(),
                Name = name,
                LastName = lastname,
                Email = email,

            };
            Accounts = new Accounts()
            {
                PersonId = Persons.PersonId,
                Id = Guid.NewGuid(),
                Budget= Budget,
                TransactionDate = DateTime.Now,
                type=type.ToString(),



            };
            using (var context = new DataContext())
            {
                context.accounts.Add(Accounts);

                context.Persons.Add(Persons);
                context.SaveChanges();
            }
        }
    }
}
