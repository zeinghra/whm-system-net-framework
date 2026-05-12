using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models
{
    public class DamagedItem
    {
        public int DamagedId { get; set; }
        public int ItemId { get; set; }
        public int SectionId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
        public int ReportedBy { get; set; }
        public DateTime DateReported { get; set; }

    }
}
