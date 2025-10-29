using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class User
    {
        private static int count = 0;
        private int _id;
        public int Id { get; private set; }
        public string FullName { get;  set; }
        public string Email { get; set; }
        public string Password { get; private set; }
        public int Age { get; set; }

        public User(string email,string password)
        {
            Id = ++count;
            Email = email;

            while (!PasswordChecker(password))
            {
                Console.Write("Try again:");
                password = Console.ReadLine();
            }
            Password = password;

        }
        public bool PasswordChecker(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;
            bool hasUpper = false;
            bool hasDigit = false;
            bool hasLower = false;

            foreach (char c in password)
            {
                if(char.IsUpper(c))
                     hasUpper = true;
                if(char.IsDigit(c))
                    hasDigit = true;
                if(char.IsLower(c))
                    hasLower = true;
            }
            return hasUpper && hasDigit && hasLower;
        }
        public string GetInfo()
        {
            return $"ID:{Id}\nFull name:{FullName}\nEmail:{Email}";
        }


    }
}
