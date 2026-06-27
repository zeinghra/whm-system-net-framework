using System.Windows;
using System.Windows.Controls;
using WHMsystemBLL;
using WHMUILayer.views;

namespace WHMUILayer
{
    /// <summary>
    /// Interaction logic for MainDashboardWindow.xaml
    /// </summary>
    public partial class MainDashboardWindow : Window
    {
        public MainDashboardWindow()
        {
            InitializeComponent();
            _UpdateUsername();
        }

        private void _UpdateUsername()
        {
            txtUserName.Text = UserSession.Username;
        }

        private void NavMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (NavMenu.SelectedIndex)
            {
                //case 0: MainContent.Content = new InventoryView(); break;
                case 0:
                    MainContent.Content = new UsersView();
                    break;
                case 1:
                    MainContent.Content = new ItemsView();
                    break;
                case 2:
                    MainContent.Content = new InventoriesView();
                    break;
                case 3:
                    MainContent.Content = new OrderView();
                    break;
                case 4:
                    MainContent.Content = new ActivityLogsView();
                    break;
                case 5:
                    MainContent.Content = new WorkersView();
                    break;
            }
        }


    }
}
