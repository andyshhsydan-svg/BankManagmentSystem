using System.ComponentModel.DataAnnotations;

namespace BankManagmentSystem.Models
{
    public class Persons
    {
        [Key]
        public Guid PersonId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public ICollection<Accounts> Accounts { get; set; }

    }
}
