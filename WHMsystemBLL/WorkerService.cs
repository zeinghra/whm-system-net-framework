using System;
using System.Collections.Generic;
using System.Linq;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class WorkerService
    {
        private readonly WorkerRepository _workerRepo = new WorkerRepository();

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
        public List<Worker> GetAllWorkers()
        {
            return _workerRepo.GetAllWorkers();
        }
        public List<Worker> GetWorkersSortedByLeastRecent()
        {
            return _workerRepo.GetAllWorkers()
                    .OrderBy(w => w.LastAssignedTask ?? DateTime.MinValue)
                    .ToList();
        }
    }
}
