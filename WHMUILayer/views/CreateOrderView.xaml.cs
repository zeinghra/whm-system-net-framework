using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;
namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for CreateOrderView.xaml
    /// </summary>
    public partial class CreateOrderView : UserControl
    {
        private List<CartItemViewModel> _items;
        private CartItemViewModel _selectedItem;

        private List<CartItem> _cart = new List<CartItem>();

        public struct stPriceAndQuantity
        {
            public double price;
            public int quantity;
        }

        public CreateOrderView()
        {
            InitializeComponent();
            LoadItems();
        }
        private void LoadItems()
        {
            _items = AppServices.ItemService.GetCartItems();
            ItemsDataGrid.ItemsSource = _items;
        }
        private void ItemsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _selectedItem = (CartItemViewModel)ItemsDataGrid.SelectedItem;

            if (_selectedItem == null)
                return;

            var dialog = new QuantityDialog();

            DialogHost.Show(dialog, "OrderDialog");
        }
        private void QuantityDialogClosing(object sender, DialogClosingEventArgs e)
        {
            if (e.Parameter is stPriceAndQuantity st1)
            {
                AddToCart(_selectedItem, st1.quantity, st1.price);
            }
        }

        private void AddToCart(CartItemViewModel item, int qty, double unitprice)
        {
            // var fullItem = AppServices.ItemService.GetItemById(item.ItemId);

            _cart.Add(new CartItem
            {
                ItemId = item.ItemId,
                Quantity = qty,
                UnitPrice = unitprice
            });

            RefreshCart();
        }
        private void RefreshCart()
        {
            CartDataGrid.ItemsSource = null;
            CartDataGrid.ItemsSource = _cart.ToList();
        }
        private void btnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_cart == null || _cart.Count == 0)
            {
                MessageBox.Show("Cart is empty");
                return;
            }

            var order = new OrderDTO
            {
                CustomerId = 1000, // تسكيج
                CartItems = _cart
            };

            bool result = AppServices.OrderService.PlaceOrder(order);


            if (result)
            {
                MessageBox.Show("Order placed successfully");

                _cart.Clear();
                RefreshCart();
            }
            else
            {
                MessageBox.Show("Failed to place order");
            }
        }

        private void btnCloseDialog_Click(object sender, RoutedEventArgs e)
        {
            DialogHost.Close("RootDialog", null);
        }

    }
}
