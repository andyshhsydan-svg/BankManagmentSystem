namespace BankManagmentSystem.Services
{
    public class Actions
    {
        public Actions() { }    
        public string CreatePassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
      var random = new Random();
            var password = new char[12];
            for (int i = 0; i < 12; i++)
                password[i] = chars[random.Next(chars.Length)];
            return new string(password);



        }

       
    }
}
