using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models
{
    public class StockTransaction
    {
        public  enum enTransactionType { IN = 1 , OUT = 2 };
        public enum enReferenceType { Order = 1 , Manual = 2 , Return=3, Damage=4 };
        public int TransactionId { get; set; }
        public int ItemId { get; set; }
        public int SectionId { get; set; }
        public int UserId { get; set; }
        public enTransactionType Type { get; set; }
        public int Quantity { get; set; }
        public enReferenceType ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public DateTime TransactionDate { get; set; }

    }
}
