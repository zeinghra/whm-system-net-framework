using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using WHMsystem.Models;
using WHMsystemBLL;

namespace WHMUILayer.views
{
    public partial class WorkerTasksDialog : UserControl
    {
        private Worker _currentWorker;

        // The constructor requires the Worker object passed from the WorkersView
        public WorkerTasksDialog(Worker worker)
        {
            InitializeComponent();
            _currentWorker = worker;

            _PopulateWorkerInfo();
            _LoadTasks();
        }

        private void _PopulateWorkerInfo()
        {
            if (_currentWorker == null) return;

            txtTitle.Text = $"Task Overview: {_currentWorker.FirstName}";
            txtWorkerName.Text = $"{_currentWorker.FirstName} {_currentWorker.LastName}";
            txtWorkerContact.Text = $"Email: {_currentWorker.Email}  |  Phone: {_currentWorker.Phone}";

            if (_currentWorker.IsAvailable)
            {
                txtWorkerStatus.Text = "Status: Available";
                txtWorkerStatus.Foreground = Brushes.Green;
            }
            else
            {
                txtWorkerStatus.Text = "Status: Unavailable";
                txtWorkerStatus.Foreground = Brushes.Red;
            }
        }

        private void _LoadTasks()
        {
            // Fully qualifying the custom Task model to avoid System.Threading.Tasks collisions
            List<WHMsystem.Models.Task> workerTasks = new List<WHMsystem.Models.Task>();

            // ASSUMPTION: You have a method in your BLL to fetch tasks by the WorkerId.
            // If the method name is different, update the line below to match your AppServices.
            var fetchedTasks = AppServices.TaskService.GetTasksByWorkerId(_currentWorker.WorkerId);

            if (fetchedTasks != null)
            {
                workerTasks = fetchedTasks;
            }

            TasksDataGrid.ItemsSource = workerTasks;
        }
    }
}