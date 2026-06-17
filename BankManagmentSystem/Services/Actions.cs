using BankManagmentSystem.Interfaces;
using BankManagmentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagmentSystem.Services
{
    public class Actions : IActions
    {
        public List<Persons> Persons=new List<Persons>(); 
        public List<Acoount> Acoounts=new List<Acoount>(); 
        public Actions() { }
        public  string CreatePassword()
        {
            string password = "";
            Random rnd = new Random();
            for(int i = 0; i < 12; i++)
            {
                password += rnd.Next();
            }
            return password;
        }
        public bool Deposit(int amount)
        {
            try
            {
                var account = Acoounts.FirstOrDefault();
                if (account == null)
                    throw new NullReferenceException("حسابی وجود ندارد");

                using (var Context = new DataContext())
                {
                    var acc = Context.Accounts.FirstOrDefault(p => p.Id == account.Id);
                    acc.Budget += amount;
                    Context.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public bool Transfer(Guid Source, int amount, Guid DestinationId)
        {
            try
            {
                var source = Acoounts.FirstOrDefault(p => p.Id == Source);
                var destination = Acoounts.FirstOrDefault(p => p.Id == DestinationId);
                if (destination == null)
                {
                    throw new NullReferenceException(".این حساب بانکی وجود ندارد");
                }
                if (source.Budget >= amount)
                {
                    using (var Context = new DataContext())
                    {
                        var account1 = Context.Accounts.FirstOrDefault(p => p.Id == Source);
                        var account2 = Context.Accounts.FirstOrDefault(p => p.Id == DestinationId);
                        account2.Budget += amount;
                        account1.Budget -= amount;
                        Context.SaveChanges();
                    }
                    return true;
                }
                else if (source.Budget < amount)
                {
                    {
                        throw new Exception(".موجودی حساب کافی نیست");
                       
                    }


                }
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            
            
        }

        public bool Withdrawal(int amount)
        {
            try
            {
                var account = Acoounts.FirstOrDefault();
                if (account == null)
                    throw new NullReferenceException("این حساب وجود ندارد ");

                if (account.Budget < amount)
                    throw new Exception("موجودی حساب کافی نیست.");

                using (var Context = new DataContext())
                {
                    var acc = Context.Accounts.FirstOrDefault(p => p.Id == account.Id);
                    acc.Budget -= amount;
                    Context.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }

        }
        public bool Save(Guid Source,int amount)
        {
            try
            {
                var account = Acoounts.FirstOrDefault(p => p.Id == Source);
                if (account == null)
                {
                    throw new Exception(".این حساب وجود ندارد");

                }
                else
                {
                    using(var Context = new DataContext())
                    {
                        var source=Context.Accounts.FirstOrDefault(p => p.Id==Source);
                        source.Budget += amount;
                        Context.SaveChanges();
                        return true;
                    }
                }
               

            } catch (Exception e) { 
            Console.WriteLine(e.Message);  
                return false;
            }

        }
    }
}
