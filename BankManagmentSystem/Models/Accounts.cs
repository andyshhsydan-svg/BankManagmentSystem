using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace BankManagmentSystem.Models
{
    public class Accounts
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string type { get; set; } = string.Empty;   // nullable (?) برداشته شد

        public int Budget { get; set; }

        public DateTime TransactionDate { get; set; }

        public Guid PersonId { get; set; }

        public Persons Persons { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}