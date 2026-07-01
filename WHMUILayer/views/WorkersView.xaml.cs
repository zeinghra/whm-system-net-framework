using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;

namespace WHMUILayer.views
{
    public partial class WorkersView : UserControl
    {
        private List<Worker> _Workers;
        private System.Windows.Threading.DispatcherTimer _debounceTimer;

        public WorkersView()
        {
            InitializeComponent();
            _LoadAvailabilityFilter();
            _LoadWorkers();
        }

        private void _LoadAvailabilityFilter()
        {
            // Replaced Categories with a useful Availability filter
            var filters = new List<string>
            {
                "--- All Workers ---",
                "Available",
                "Unavailable"
            };

            cmbFilterByAvailability.ItemsSource = filters;
            cmbFilterByAvailability.SelectedIndex = 0;
        }

        private void _LoadWorkers()
        {
            // Assuming AppServices has a WorkerService
            _Workers = AppServices.WorkerService.GetAllWorkers();
            WorkersDataGrid.ItemsSource = _Workers;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txbSearchWorker.Text = string.Empty;
            cmbFilterByAvailability.SelectedIndex = 0;
            _LoadWorkers();
        }

        // --- BUTTON ACTIONS ---

        private void btnAddWorker_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddWorkerDialog();
            DialogHost.Show(dialog, "AddWorkerDialog");
        }

        private void btnUpdateWorker_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is Worker selectedWorker)
            {
                var dialog = new AddWorkerDialog(AppServices.WorkerService.GetWorkerById(selectedWorker.WorkerId));
                DialogHost.Show(dialog, "AddWorkerDialog");
            }
            else
            {
                MessageBox.Show("Please select a worker to update.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDeleteWorker_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is Worker selectedWorker)
            {
                if (MessageBox.Show($"Are you sure you want to delete {selectedWorker.FirstName}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (AppServices.WorkerService.DeleteWorker(selectedWorker.WorkerId))
                    {
                        MessageBox.Show("Worker Deleted Successfully");
                        _LoadWorkers();
                    }
                    else
                    {
                        MessageBox.Show("Failed To Delete Worker.");
                    }
                }
            }
        }

        // NEW: View Tasks Logic
        private void btnViewTasks_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is Worker selectedWorker)
            {
                // Open the dialog specifically for the selected worker's tasks
                var dialog = new WorkerTasksDialog(selectedWorker);
                DialogHost.Show(dialog, "AddWorkerDialog"); // Uses the same DialogHost wrapper in the XAML
            }
            else
            {
                MessageBox.Show("Please select a worker to view their tasks.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // --- DIALOG CLOSING LOGIC ---

        private void DialogClosing(object sender, DialogClosedEventArgs eventArgs)
        {
            // Create a WorkerDialogResult class (similar to ItemDialogResult) to handle this
            if (eventArgs.Parameter is WorkerDialogResult result && result != null)
            {
                if (result.IsEditMode)
                {
                    AppServices.WorkerService.UpdateWorker(result.worker);
                }
                else
                {
                    AppServices.WorkerService.AddNewWorker(result.worker);
                }

                _LoadWorkers();
            }
        }

        // --- SEARCH AND FILTER LOGIC ---

        private void txbSearchWorker_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_debounceTimer == null)
            {
                _debounceTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
                _debounceTimer.Tick += (s, args) =>
                {
                    _debounceTimer.Stop();
                    ApplyFilters();
                };
            }

            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void cmbFilterByAvailability_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_Workers == null) return;

            var filteredList = _Workers.AsEnumerable();

            // 1. Filter by Availability
            if (cmbFilterByAvailability.SelectedItem != null)
            {
                string selectedFilter = cmbFilterByAvailability.SelectedItem.ToString();
                if (selectedFilter == "Available")
                {
                    filteredList = filteredList.Where(w => w.IsAvailable == true);
                }
                else if (selectedFilter == "Unavailable")
                {
                    filteredList = filteredList.Where(w => w.IsAvailable == false);
                }
            }

            // 2. Filter by Search Text (Checks First Name, Last Name, and Email)
            string query = txbSearchWorker.Text;
            if (!string.IsNullOrWhiteSpace(query))
            {
                filteredList = filteredList.Where(w =>
                    (w.FirstName != null && w.FirstName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (w.LastName != null && w.LastName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (w.Email != null && w.Email.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                );
            }

            // 3. Update UI
            WorkersDataGrid.ItemsSource = null;
            WorkersDataGrid.ItemsSource = filteredList.ToList();
        }

        private void btnCompleteAllTasks_Click(object sender, RoutedEventArgs e)
        {
            if (AppServices.TaskService.CompleteAllTasks())
                MessageBox.Show("All Tasks Set to Done");
            else
                MessageBox.Show("Failed");

        }
    }
}