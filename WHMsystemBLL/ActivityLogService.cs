using System;
using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class ActivityLogService
    {
        private readonly ActivityLogRepository _logRepo;

        public ActivityLogService()
        {
            _logRepo = new ActivityLogRepository();
        }

        public bool AddNewLog(ActivityLog log)
        {
            log.TimeStamp = DateTime.Now;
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
