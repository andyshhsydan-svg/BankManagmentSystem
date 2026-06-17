using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankManagmentSystem.Models
{
    public class Acoount
    {
        [Key]
        public Guid Id { get; set; }
        public int Budget { get; set; }
        public string type { get; set; }
        public DateTime Historyoftransaction;
    }
}
