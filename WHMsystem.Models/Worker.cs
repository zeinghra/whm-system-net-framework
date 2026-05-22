using System;

namespace WHMsystem.Models
{
    public class Worker
    {
        public int WorkerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime? LastAssignedTask { get; set; }
    }
}
