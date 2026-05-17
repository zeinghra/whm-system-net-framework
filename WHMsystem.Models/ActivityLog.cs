using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WHMsystem.Models
{
    public class ActivityLog
    {
        public enum enActivityAction { Login,Logout, Add, Update, Delete };
        public  int LogId { get; set; }
        public int UserId { get; set; }
        public enActivityAction Action { get; set; }
        public string TableName { get; set; }
        public int? RecordId { get; set; }
        public string Details { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
