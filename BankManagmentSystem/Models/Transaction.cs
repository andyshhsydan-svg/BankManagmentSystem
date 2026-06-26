using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace BankManagmentSystem.Models
{
    
        public enum TransactionType
        {
            Deposit,
            Withdrawal,
            Transfer
        }

        public class Transaction
        {
            [Key]
            public Guid Id { get; set; }

            public Guid AccountId { get; set; }
            public Accounts Account { get; set; }

            public string type{get; set; }

            public int Amount { get; set; }

            // برای انتقال: شناسه حساب مقصد
            public Guid? DestinationAccountId { get; set; }

            public DateTime Date { get; set; }

            // موجودی بعد از تراکنش
            public int BalanceAfter { get; set; }
        }
    }

