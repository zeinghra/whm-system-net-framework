using System.Windows;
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
            if (CheckWhiteSpace())
            {

                if (AppServices.UserService.Login(txtUserName.Text, txtPassword.Password))
                {

                    MainDashboardWindow mainDashboardWindow = new MainDashboardWindow();

                    mainDashboardWindow.Show();

                    Application.Current.MainWindow = mainDashboardWindow;

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username or Password Incorrect!", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
        }
    }
}