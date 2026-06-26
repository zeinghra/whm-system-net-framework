using System;

namespace WHMsystem.Models.ViewModels
{
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }   
        public DateTime CreatedAt { get; set; }
    }
}
