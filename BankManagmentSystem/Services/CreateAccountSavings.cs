using BankManagmentSystem.Interfaces;
using BankManagmentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace BankManagmentSystem.Services
{
    internal class CreateAccountSavings 
    {
      public  Persons persons;
       public Acoount Acoount;
       public CreateAccountSavings(string name, string lastname, string email, int budget)
        {

            Actions actions = new Actions();
            persons = new Persons();
            Acoount = new Acoount();
            Acoount.Id = Guid.NewGuid();
            Acoount.Budget = budget;
            Acoount.type = "Savings";
            persons.Name = name;
            persons.PersonId = Acoount.Id;
            persons.Email = email;
            persons.Password = actions.CreatePassword();
            Acoount.Historyoftransaction = DateTime.Now;



            using (var context = new DataContext())
            {

                context.Persons.Add(persons);
                context.Accounts.Add(Acoount);

                context.SaveChanges();
            }

        }
    }
}
