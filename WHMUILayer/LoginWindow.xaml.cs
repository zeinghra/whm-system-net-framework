using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WHMsystem.Models;
using WHMsystemBLL;

namespace WHMUILayer
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private readonly UserService _userServ=new UserService();
        private bool CheckWhiteSpace()
        {

            if (txtUserName.Text == "" && txtPassword.Password == "")
            {
                txtUserName.Focus();
                lblUser.Visibility = Visibility.Visible;
                lblPassword.Visibility = Visibility.Visible;
                return false;
            }
            if (txtUserName.Text == "")
            {
                txtUserName.Focus();
                lblUser.Visibility = Visibility.Visible;
                return false;
            }
            if (txtPassword.Password == "")
            {
                txtPassword.Focus();
                lblPassword.Visibility = Visibility.Visible;
                return false;
            }
            return true;
        }
        private void ResetVisibility()
        {
            lblUser.Visibility = Visibility.Hidden;
            lblPassword.Visibility = Visibility.Hidden;
        }
        private void btnSignIn_Click(object sender, RoutedEventArgs e)
        {
            ResetVisibility();
            if(CheckWhiteSpace())
            {
                
                if(_userServ.Login(txtUserName.Text,txtPassword.Password))
                {
                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Enter Again");
                }
                
            }
        }
    }
}
