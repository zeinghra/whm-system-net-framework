using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;

namespace WHMUILayer.views
{
    public partial class AddWorkerDialog : UserControl
    {
        private readonly bool _isEditMode;
        private readonly int _workerId;

        // Constructor 1: ADD MODE (Triggered when creating a new worker)
        public AddWorkerDialog()
        {
            InitializeComponent();
            _isEditMode = false;
            txtTitle.Text = "Add New Worker";
        }

        // Constructor 2: EDIT MODE (Triggered when a worker is passed in to update)
        public AddWorkerDialog(Worker workerToEdit)
        {
            InitializeComponent();
            _isEditMode = true;
            txtTitle.Text = "Update Worker Details";

            // Retain the ID so the database knows which record to update
            _workerId = workerToEdit.WorkerId;

            // Populate the form with existing data
            txtFirstName.Text = workerToEdit.FirstName;
            txtLastName.Text = workerToEdit.LastName;
            txtEmail.Text = workerToEdit.Email;
            txtPhone.Text = workerToEdit.Phone;
            txtAddress.Text = workerToEdit.Address;
            chkIsAvailable.IsChecked = workerToEdit.IsAvailable;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Basic Validation
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First and Last Name are required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Map UI fields back to the model
            var mappedWorker = new Worker
            {
                WorkerId = _workerId, // Will be 0 if Add Mode, which is fine for DB auto-increment
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                IsAvailable = chkIsAvailable.IsChecked ?? false
            };

            // Package the data into the result class we created
            var result = new WorkerDialogResult
            {
                worker = mappedWorker,
                IsEditMode = _isEditMode
            };

            // Pass the result back to the parent view (WorkersView.xaml) to trigger the DialogClosing event
            DialogHost.CloseDialogCommand.Execute(result, this);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Close the dialog and pass null, which tells the parent view to do nothing
            DialogHost.CloseDialogCommand.Execute(null, this);
        }
    }
}