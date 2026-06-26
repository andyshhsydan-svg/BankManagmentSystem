using BankManagmentSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BankManagmentSystem.Helpers
{
    public static class Validators
    {
        public static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            return Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool ValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return name.Length >= 2;
        }

        public static bool ValidLastName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return name.Length >= 2;
        }

        public static bool ValidAmount(int amount)
        {
            return amount > 0;
        }

        // اصلاح شده
        public static Persons? IsLogin(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            using (var context = new DataContext())
            {
                email = email.Trim();
                password = password.Trim();

                // جستجوی宽容‌تر برای دیباگ
                var person = context.Persons
                    .FirstOrDefault(p =>
                        p.Email.Trim().Equals(email, StringComparison.OrdinalIgnoreCase) &&
                        p.Password == password);

                return person;
            }
        }
    }
}