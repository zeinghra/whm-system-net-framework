using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystemBLL;

namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for OrderView.xaml
    /// </summary>
    public partial class OrderView : UserControl
    {
        public OrderView()
        {
            InitializeComponent();
            _LoadOrders();
            _LoadStatuses();
        }

        private void _LoadOrders()
        {
            // Assuming your BLL has a method to get all orders
            OrdersDataGrid.ItemsSource = AppServices.OrderService.GetAllOrders();
        }

        private void _LoadStatuses()
        {
            // Assuming you have a list of statuses for the filter
            cmbStatusFilter.ItemsSource = new List<string> { "All", "Pending", "Completed", "Cancelled" };
        }

        // 1. Handle Add New Order
        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CreateOrderView();

            // This shows the CreateOrderView as a popup dialog
            DialogHost.Show(dialog, "RootDialog");
        }

        // 2. Handle View Order Details
        private void btnViewOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            // Get selected order from DataGrid
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                // Pass the selected object to the constructor of the details view
                var dialog = new OrderDetailsView(selectedOrder.OrderId);
                DialogHost.Show(dialog, "RootDialog");
            }
            else
            {
                MessageBox.Show("Please select an order first.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _LoadOrders();
        }
    }
}
