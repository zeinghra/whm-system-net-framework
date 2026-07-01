using System.Collections.Generic;
using System.Linq;
using WHMsystemDAL;
using Models = WHMsystem.Models;

namespace WHMsystemBLL
{
    public class TaskService
    {
        private readonly TaskRepository _tasksRepo;

        public TaskService() { _tasksRepo = new TaskRepository(); }

        public Models.Task GetTaskById(int taskId)
        {
            return _tasksRepo.GetTaskById(taskId);
        }
        public bool AddNewTask(Models.Task task)
        {
            return _tasksRepo.AddNewTask(task);
        }
        public bool DeleteTask(int taskId)
        {
            return _tasksRepo.DeleteTask(taskId);
        }
        public bool UpdateTask(Models.Task task)
        {
            return _tasksRepo.UpdateTask(task);
        }
        public List<Models.Task> GetAllTasks()
        {
            return _tasksRepo.GetAllTasks();
        }
        public List<Models.Task> GetTasksByOrderId(int orderId)
        {
            return _tasksRepo.GetTasksByOrderId(orderId);
        }
        public List<Models.Task> GetTasksByWorkerId(int orderId)
        {
            return _tasksRepo.GetTasksByWorkerId(orderId);
        }
        public List<Models.Task> GetAllPendingTasks()
        {
            return _tasksRepo.GetAllTasks().Where(t => t.Status == Models.Task.enTaskStatus.Pending).ToList();
        }
        public bool CompleteAllTasks()
        {
            return _tasksRepo.CompleteAllTasks();
        }
    }
}
