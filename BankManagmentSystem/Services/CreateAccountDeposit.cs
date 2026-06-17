using BankManagmentSystem.Interfaces;
using BankManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagmentSystem.Services
{
    public class CreateAccountDeposit   {
     public   Persons persons;
      public  Acoount  Acoount;
        Actions action = new Actions();
        public CreateAccountDeposit(string name, string lastname, string email, int budget)
        {

            persons = new Persons();
            Acoount = new Acoount();
            Acoount.Id = Guid.NewGuid();
            Acoount.Budget = budget;
            Acoount.type = "Deposit";
            persons.PersonId = Acoount.Id;
            persons.Name = name;
            persons.PersonId = Acoount.Id;
            persons.Email = email;
            persons.Password = action.CreatePassword();
            Acoount.Historyoftransaction=DateTime.Now;

            using (var context = new DataContext())
            {

                context.Persons.Add(persons);
                context.Accounts.Add(Acoount);
                context.SaveChanges();
            }

        }
      
       
    }
}
