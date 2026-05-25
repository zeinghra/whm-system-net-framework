using System;
using System.Collections.Generic;
using System.Linq;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class WorkerService
    {
        private readonly WorkerRepository _workerRepo;

        public WorkerService()
        {
            _workerRepo = new WorkerRepository();
        }

        public Worker GetWorkerById(int workerId)
        {
            return _workerRepo.GetWorkerById(workerId);
        }
        public bool AddNewWorker(Worker worker)
        {
            return _workerRepo.AddNewWorker(worker);
        }
        public bool DeleteWorker(int workerId)
        {
            return _workerRepo.DeleteWorker(workerId);
        }
        public bool UpdateWorker(Worker worker)
        {
            return (_workerRepo.UpdateWorker(worker));
        }
        public bool UpdateLastAssignedDate(int workerId, DateTime lastAssignedDate)
        {
            if (lastAssignedDate == null) // can't reassign date to null
                return false;
            return _workerRepo.UpdateWorkerLastAssignedDate(workerId, lastAssignedDate);
        }
        public List<Worker> GetAllWorkers()
        {
            return _workerRepo.GetAllWorkers();
        }
        public List<Worker> GetAvailableWorkersSortedByLeastRecent()
        {
            return _workerRepo.GetAllWorkers()
                    .OrderBy(w => w.LastAssignedTask ?? DateTime.MinValue)
                    .Where(w => w.IsAvailable)
                    .ToList();
        }
    }
}
