using System;

namespace WHMsystem.Models
{
    public class Alert
    {
        public int AlertId { get; set; }
        public int ItemId { get; set; }
        public int SectionId { get; set; }
        public int AlertType { get; set; }
        public string Message { get; set; }
        public bool IsResolved { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
