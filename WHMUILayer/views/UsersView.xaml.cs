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
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;
using WHMsystem.Models;
using MaterialDesignThemes.Wpf;


namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for UsersView.xaml
    /// </summary>
    public partial class UsersView : UserControl
    {
        private List<UserViewModel> _Users;
        public UsersView()
        {
            InitializeComponent();
            _LoadUsers();
        }
        private void _LoadUsers()
        {
            _Users = AppServices.UserService.GetAllUsersWithRoleName();
            UsersDataGrid.ItemsSource=_Users;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _LoadUsers();
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddUserDialog();
            DialogHost.Show(dialog , "AddUserDialog");
        }

        private void btnUpdateUser_Click(object sender, RoutedEventArgs e)
        {
            UserViewModel user = (UserViewModel)UsersDataGrid.SelectedItem;
            if (user == null) return;

            var dialog = new AddUserDialog(AppServices.UserService.GetUserById(user.UserId));
            DialogHost.Show(dialog, "AddUserDialog");
        } 
        private void DialogClosing(object sender, DialogClosedEventArgs eventArgs)
        {
            if (eventArgs.Parameter is UserDialogResult result && result != null)
            {
                if (result.IsEditMode)
                {
                    AppServices.UserService.UpdateUser(result.user);
                }
                else
                {
                    AppServices.UserService.AddNewUser(result.user);
                }
                _LoadUsers();
            }
        }

        private void btnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            UserViewModel user = (UserViewModel)UsersDataGrid.SelectedItem;
            if(user == null) return;

            if (AppServices.UserService.DeleteUser(user.UserId))
            {
                MessageBox.Show("User Deleted Successfully");
                _LoadUsers();
            }
            else MessageBox.Show("Faild to Delete User");
        }
    }
}
