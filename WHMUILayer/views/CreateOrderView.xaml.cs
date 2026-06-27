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
using WHMsystemBLL;
namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for CreateOrderView.xaml
    /// </summary>
    public partial class CreateOrderView : UserControl
    {
        private List<ItemViewModel> _items = new List<ItemViewModel>();
        private ItemViewModel _selectedItem;
        public CreateOrderView()
        {
            InitializeComponent();
            LoadItems();
        }
        private void LoadItems()
        {
            _items = AppServices.ItemService.GetAllItemsWithCategoryNamesAndSuppliers();
            ItemsDataGrid.ItemsSource = _items;
        }
        private void ItemsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            _selectedItem = ItemsDataGrid.SelectedItem as ItemViewModel;

            if (_selectedItem == null)
                return;

            var dialog = new QuantityDialog();

            DialogHost.Show(dialog, "OrderDialog", QuantityDialogClosing);
        }
        private void QuantityDialogClosing(object sender, DialogClosingEventArgs e)
        {
            if (e.Parameter is int qty)
            {
                AddToCart(_selectedItem, qty);
            }
        }
        private List<CartItem> _cart = new List<CartItem>();

        private void AddToCart(ItemViewModel item, int qty)
        {
            var fullItem = AppServices.ItemService.GetItemById(item.ItemId);

            _cart.Add(new CartItem
            {
                ItemId = fullItem.ItemId,
                Quantity = qty,
                UnitPrice = 10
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
                CustomerId = 1, // تسكيج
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
    }
}
