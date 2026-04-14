using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp2.Model
{
    internal class User : ObservableObject
    {
        public int Id { get; set; } = 0;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Nickname { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public User() { }
        public User(int id, string firtName, string lastName, string email, string nickName, string password)
        {
            Id = id;
            FirstName = firtName;
            LastName = lastName;
            Email = email;
            Nickname = nickName;
            Password = password;
        }
        
        public override string ToString()
        {
            return $"{LastName} {FirstName}  - {Nickname}";
        }
    }
}
