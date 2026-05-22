using System;

namespace WHMsystem.Models
{
    public class Order
    {
        public enum enOrderStatus { Pending = 1, Preparing = 2, Done = 3 };
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public DateTime PlacedDate { get; set; }
        public enOrderStatus Status { get; set; }
        public double? TotalValue { get; set; }
        public DateTime? FullFillmentDate { get; set; }
    }
}
