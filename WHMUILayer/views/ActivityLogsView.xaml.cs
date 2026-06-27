using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WHMsystem.Models;
using WHMsystemBLL;

namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for ActivityLogsView.xaml
    /// </summary>
    public partial class ActivityLogsView : UserControl
    {
        // Holds the master list of logs directly from the database
        private List<ActivityLog> _logs = new List<ActivityLog>();
        private System.Windows.Threading.DispatcherTimer _debounceTimer;

        public ActivityLogsView()
        {
            InitializeComponent();
            _LoadFilterByType();
            _LoadLogs();
        }

        private void _LoadLogs()
        {
            // Fetch logs using your ActivityLogService
            _logs = AppServices.ActivityLogService.GetLogs() ?? new List<ActivityLog>();
            LogsDataGrid.ItemsSource = _logs;
        }

        private void _LoadFilterByType()
        {
            // Create a list that combines a default "All Actions" string with the Enum values
            var filterItems = new List<object> { "All Actions" };

            foreach (var value in Enum.GetValues(typeof(ActivityLog.enActivityAction)))
            {
                filterItems.Add(value);
            }

            cmbFilter.ItemsSource = filterItems;
            cmbFilter.SelectedIndex = 0; // Default to "All Actions"
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void txbSearchInventory_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_debounceTimer == null)
            {
                // 300ms delay provides a highly responsive search experience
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

        private void ApplyFilters()
        {
            if (_logs == null) return;

            var filteredList = _logs;

            // 1. Filter by Action Type Enum
            // If the selected item is an instance of the enum, apply the filter.
            // If it's the "All Actions" string, it skips this block and keeps everything.
            if (cmbFilter.SelectedItem is ActivityLog.enActivityAction selectedAction)
            {
                filteredList = filteredList.Where(l => l.Action == selectedAction).ToList();
            }

            // 2. Filter by search text mapping to TableName
            string query = txbSearchInventory.Text;
            if (!string.IsNullOrWhiteSpace(query))
            {
                filteredList = filteredList
                    .Where(l => l.TableName != null && l.TableName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            // 3. Update the UI DataGrid
            LogsDataGrid.ItemsSource = null;
            LogsDataGrid.ItemsSource = filteredList;
        }

        private void Reset()
        {
            _LoadLogs();
            if (cmbFilter.Items.Count > 0)
            {
                cmbFilter.SelectedIndex = 0;
            }
            txbSearchInventory.Text = string.Empty;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Reset();
        }
    }
}