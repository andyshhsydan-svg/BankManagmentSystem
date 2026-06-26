using System.ComponentModel.DataAnnotations;

namespace BankManagmentSystem.Models
{
    public class CreateAccountRequest
    {
        [Required(ErrorMessage = "نام الزامی است")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "نام خانوادگی الزامی است")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر وارد کنید")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "مبلغ اولیه الزامی است")]
        [Range(1, int.MaxValue)]
        public int Budget { get; set; }

        [Required(ErrorMessage = "نوع حساب الزامی است")]
        public string AccountType { get; set; } = string.Empty;
    }
}