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
using WHMsystemBLL;
using WHMsystem.Models;
using MaterialDesignThemes.Wpf;
namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for OrderDetailsView.xaml
    /// </summary>
    public partial class OrderDetailsView : UserControl
    {
        
        private Order _order=new Order();

        public OrderDetailsView(int orderId)
        {
            InitializeComponent();
            
            _order=AppServices.OrderService.GetOrderById(orderId);
            LoadOrderDetails();
            LoadOrderItem();
        }

        private void LoadOrderItem()
        {
            var items = AppServices.OrderService.GetAllOrderItemWithItemAndSectionName(_order.OrderId);

            OrderItemsGrid.ItemsSource = items;
        }
        private void LoadOrderDetails()
        {
            var orderDet = AppServices.OrderService. GetOrderDetailsById(_order.OrderId);
            if (orderDet != null)
            {
                txtOrderId.Text = orderDet.OrderId.ToString();
                txtCustomer.Text = orderDet.CustomerName;
                txtPrice.Text=orderDet.TotalPrice.ToString();
                txtStatus.Text = orderDet.OrderStatus.ToString();
            }
        }

        private void btnPrepare_Click(object sender, RoutedEventArgs e)
        {
           
            if(_order!=null&&_order.Status==Order.enOrderStatus.Preparing)
            {
                MessageBox.Show("This Order is allready Preparing","Wrong",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }
            if(_order != null && _order.Status==Order.enOrderStatus.Done)
            {
                MessageBox.Show("This Order is Done", "Wrong", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = AppServices.OrderService.PrepareOrder(_order.OrderId);

            if (result)
            {
                MessageBox.Show("Order moved to Preparing");

                LoadOrderDetails();
            }
            else
            {
                MessageBox.Show("Failed to prepare order");
            }
        }

        private void btnFulfill_Click(object sender, RoutedEventArgs e)
        {
            if (_order != null && _order.Status == Order.enOrderStatus.Pending)
            {
                MessageBox.Show("You cannot it has not been prepared", "Wrong", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_order != null && _order.Status == Order.enOrderStatus.Done)
            {
                MessageBox.Show("This Order is Already Done", "Wrong", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = AppServices.OrderService.FullFillOrder(_order.OrderId);


            if (result)
            {
                MessageBox.Show("Order completed");

                LoadOrderDetails();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogHost.Close("RootDialog",null);
        }
    }
}
