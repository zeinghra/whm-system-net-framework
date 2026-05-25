using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class AlertService
    {
        private readonly AlertRepository _alertRepo;

        public AlertService()
        {
            AlertRepository _alertRepo = new AlertRepository();
        }

        public List<Alert> GetAllAlerts()
        {
            return _alertRepo.GetAllAlerts();
        }

        // Get a Alerts by its id
        public Alert GetAlertById(int id)
        {
            return _alertRepo.GetAlertById(id);
        }

        // Create a new Alerts
        public bool AddNewAlert(Alert Alerts)
        {
            return _alertRepo.AddNewAlert(Alerts);
        }

        // Update an existing Alerts
        public bool UpdateAlert(int alertId)
        {
            return _alertRepo.ResolveAlert(alertId);
        }

        // Delete a Alerts by id
        public bool DeleteAlert(int id)
        {
            return _alertRepo.DeleteAlert(id);
        }
    }
}
