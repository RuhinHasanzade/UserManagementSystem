using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentSystem
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set;}

        public int Age { get; set; }    

        public User() { }

        public User(int ıd, string name, string email, string password ,int age)
        {
            Id = ıd;
            Name = name;
            Email = email;
            Password = password;
            Age = age;
        }
    }
}
