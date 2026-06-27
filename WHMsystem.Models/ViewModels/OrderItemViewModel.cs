using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models.ViewModels
{
    public class OrderItemViewModel
    {
        public string ItemName { get; set; }
        public string SectionName { get; set; } 
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
