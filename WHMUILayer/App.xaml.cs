using System.Windows;
using WHMsystemBLL;

namespace WHMUILayer
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnExit(ExitEventArgs e)
        {
            if (UserSession.IsLoggedIn)
            {
                AppServices.UserService.Logout();
            }

            base.OnExit(e);
        }
    }
}
