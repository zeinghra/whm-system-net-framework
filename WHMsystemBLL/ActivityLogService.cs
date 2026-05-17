using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WHMsystem.Models;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class ActivityLogService
    {
        private ActivityLogRepository _logRepo = new ActivityLogRepository();
        public bool AddNewLog(ActivityLog log)
        {
            return _logRepo.AddNewLog(log);
        }
        public bool DeleteLog(int logId)
        {
            return _logRepo.DeleteLog(logId);
        }
        public List<ActivityLog> GetLogs()
        {
            return _logRepo.GetAllLogs();
        }
    }
}
