using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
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

        //private void AddItem_DialogClosing(object sender, DialogClosedEventArgs eventArgs)
        //{
        //    if (eventArgs.Parameter is Item result && result != null)
        //    {
        //        AppServices.ItemService.AddNewItem(result);
        //        _LoadItems();
        //    }
        //}


        //Right Dialog Closing
        private void DialogClosing(object sender, DialogClosedEventArgs eventArgs)
        {
            if(eventArgs.Parameter is ItemDialogResult result && result!=null)
            {
                if(result.IsEditMode)
                {
                    AppServices.ItemService.UpdateItem(result.item);
                }
                else
                {
                    AppServices.ItemService.AddNewItem(result.item);
                }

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

       // private void UpdateItem_DialogClosing(object sender, DialogClosedEventArgs eventArgs)
       // {
       //     if (eventArgs.Parameter is Item result && result != null)
       //     {
       //         AppServices.ItemService.UpdateItem(result);
       //         _LoadItems();
       //     }
       // }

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


        private System.Windows.Threading.DispatcherTimer _debounceTimer; // timer object to debounce search function

        private void txbSearchItem_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_debounceTimer == null)
            {
                _debounceTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
                _debounceTimer.Tick += (s, args) =>
                {
                    _debounceTimer.Stop();
                    PerformSearch(txbSearchItem.Text);
                    
                    
                };
            }

            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void PerformSearch(string query)
        {

            if (string.IsNullOrWhiteSpace(query))
            {
                ItemsDataGrid.ItemsSource = _Items;
                return;
            }

            // Filter your existing list
            var filteredList = _Items.Where(i => i.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            ItemsDataGrid.ItemsSource = filteredList;
        }

    }
}
