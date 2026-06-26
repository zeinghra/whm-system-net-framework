using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models.ViewModels
{
    public class InventoryViewModel
    {
        public string ItemName { get; set; }
        public string SectionName { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }
        
    }
}
