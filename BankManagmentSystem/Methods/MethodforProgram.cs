using BankManagmentSystem.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagmentSystem.Methods
{
    public class MethodforProgram
    {
        public void Check(int input)
        {
            switch (input)
            {
                case 1:
                    Console.WriteLine("""
                        what kind of account do you want?
                        1-Deposit
                        2-Saving
                        3-Current
                        """); 
                    try
                    {

                        int number = int.Parse(Console.ReadLine());
                        if (number == 1 ) {
                            Console.WriteLine(" Enter your first name:");
                            string name = Console.ReadLine();
                            Console.WriteLine(" Enter your last name:");
                            string last = Console.ReadLine();

                            Console.WriteLine(" Enter your Email:");
                            string Email = Console.ReadLine();
                            Console.WriteLine("How much money do you deposit into this account?");
                            int budget=int.Parse(Console.ReadLine());
                            CreateAccountDeposit createAccountDeposit = new CreateAccountDeposit(name,last,Email,budget);

                            Console.WriteLine($"""your password is {createAccountDeposit.persons.Password} do not forget it""");
                        }
                        if (number == 2)
                        {
                            Console.WriteLine(" Enter your first name:");
                            string name = Console.ReadLine();
                            Console.WriteLine(" Enter your last name:");
                            string last = Console.ReadLine();

                            Console.WriteLine(" Enter your Email:");
                            string Email = Console.ReadLine();
                            Console.WriteLine("How much money do you deposit into this account?");
                            int budget = int.Parse(Console.ReadLine());
                            CreateAccountSavings  createAccountSavings = new CreateAccountSavings(name, last, Email, budget);

                            Console.WriteLine($"""your password is {createAccountSavings.persons.Password} do not forget it""");

                        }
                        if (number == 3)
                        {
                            Console.WriteLine(" Enter your first name:");
                            string name = Console.ReadLine();
                            Console.WriteLine(" Enter your last name:");
                            string last = Console.ReadLine();

                            Console.WriteLine(" Enter your Email:");
                            string Email = Console.ReadLine();
                            Console.WriteLine("How much money do you deposit into this account?");
                            int budget = int.Parse(Console.ReadLine());
                            CreateCurrentAccount createCurrentAccount = new CreateCurrentAccount(name, last, Email, budget);

                            Console.WriteLine($"""your password is {createCurrentAccount.persons.Password} do not forget it""");
                        }
                        else
                        {
                            throw new Exception("its out of range");
                        }

                    }
                    catch( Exception e)
                    {
                        Console.WriteLine(e);
                    }
                    



                    break;
                //case 2:


            }

        }
    }
}
