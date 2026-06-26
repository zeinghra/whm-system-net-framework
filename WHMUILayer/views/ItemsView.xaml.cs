using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystemBLL;
using WHMUILayer.views;

namespace WHMUILayer
{
    /// <summary>
    /// Interaction logic for ItemsView.xaml
    /// </summary>
    /// 


    public partial class ItemsView : UserControl
    {
        private List<ItemViewModel> _Items;
        public ItemsView()
        {
            InitializeComponent();
            _LoadItems();
        }

        private void _LoadItems()
        {
            _Items = AppServices.ItemService.GetAllItemsWithCategoryNamesAndSuppliers();
            ItemsDataGrid.ItemsSource = _Items;
        }

        private void btnRefresh_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _LoadItems();
        }

        private void btnAddItem_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // Open empty dialog form
            var dialog = new AddItemDialog();
            DialogHost.Show(dialog, "AddItemDialog");
        }

        private void AddItem_DialogClosing(object sender, DialogClosedEventArgs eventArgs)
        {
            if (eventArgs.Parameter is Item result && result != null)
            {
                AppServices.ItemService.AddNewItem(result);
                _LoadItems();
            }
        }

        private void btnUpdateItem_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            ItemViewModel item = (ItemViewModel)ItemsDataGrid.SelectedItem;
            if (item == null)
                return;
            var dialog = new AddItemDialog(AppServices.ItemService.GetItemById(item.ItemId));
            DialogHost.Show(dialog, "AddItemDialog");
        }

        private void UpdateItem_DialogClosing(object sender, DialogClosedEventArgs eventArgs)
        {
            if (eventArgs.Parameter is Item result && result != null)
            {
                AppServices.ItemService.UpdateItem(result);
                _LoadItems();
            }
        }

        private void btnDeleteItem_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Item item = (Item)ItemsDataGrid.SelectedItem;
            if (item == null)
                return;
            if (AppServices.ItemService.DeleteItem(item.ItemId))
            {
                MessageBox.Show("Item Deleted Successfully");
                _LoadItems();
            }
            else
                MessageBox.Show("Failed To Delete Item");

        }

        
    }
}
