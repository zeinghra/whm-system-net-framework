using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;

namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for AddUserDialog.xaml
    /// </summary>
    public partial class AddUserDialog : UserControl
    {
        private User _existingUser;
        private bool _isEditMode = false;
        public AddUserDialog()
        {
            InitializeComponent();
            _isEditMode = false;
            txtTitle.Text = "Add New User";
        }
        public AddUserDialog(User userToEdit)
        {
            InitializeComponent();
            _isEditMode = true;
            _existingUser = userToEdit;
            txtTitle.Text = "Update User";
            _FillFormFields();
        }
        private void _LoadDropDownData()
        {
            cmbRole.ItemsSource = AppServices.RoleService.GetAllRoles();

            cmbRole.DisplayMemberPath = "Name";
            cmbRole.SelectedValuePath = "RoleId";
        }
        private void _FillFormFields()
        {
            txtUserName.Text = _existingUser.Username;
            txtPassword.Password = _existingUser.Password;
            txtFirstName.Text = _existingUser.FirstName;
            txtLastName.Text = _existingUser.LastName;
            txtEmail.Text= _existingUser.Email;
            cmbRole.SelectedValue = _existingUser.RoleId;
            chkIsActive.IsChecked = _existingUser.IsActive;
        }
        private bool _IsThereEmptyBoxes()
        {
            if (txtUserName.Text == "" || txtFirstName.Text == "" || txtLastName.Text == "" || txtPassword.Password == "" || txtEmail.Text == "")
            {
                return true;
            }
            else return false;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if(_IsThereEmptyBoxes())     
            {
                MessageBox.Show("You have to fill all boxes","Validation Error",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }

            UserDialogResult result = new UserDialogResult();

            User resultUser = _isEditMode ? _existingUser : new User();
            resultUser.Username = txtUserName.Text;
            resultUser.Password = txtPassword.Password;
            resultUser.FirstName = txtFirstName.Text;
            resultUser.LastName = txtLastName.Text;
            resultUser.Email = txtEmail.Text;
            resultUser.CreatedAt = DateTime.Now;
            resultUser.RoleId=Convert.ToInt32(cmbRole.SelectedValue);
            resultUser.IsActive = chkIsActive.IsChecked ?? false;

            result.user= resultUser;
            result.IsEditMode = _isEditMode;

            DialogHost.Close("AddUserDialog", result);

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogHost.Close("AddUserDialog", null);
        }
    }
}
