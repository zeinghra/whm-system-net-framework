using System.Collections.Generic;

namespace WHMsystem.Models
{
    public class OrderDTO
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public List<CartItem> CartItems { get; set; }
    }
}
