using System;

namespace WHMsystem.Models
{
    public class Inventory
    {
        public int ItemId { get; set; }
        public int SectionId { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }

    }
}
