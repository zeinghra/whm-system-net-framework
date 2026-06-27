using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models.ViewModels
{
    public class OrderDetailsViewModel
    {public enum enOrderStatus { Pending = 1, Preparing = 2, Done = 3 };
        public int OrderId;
        public string CustomerName { get; set; }
        public double? TotalPrice { get; set; }
        public enOrderStatus OrderStatus { get; set; }

    }
}
