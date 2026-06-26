using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for InventoriesView.xaml
    /// </summary>
    public partial class InventoriesView : UserControl
    {
        List<InventoryViewModel> _inventories = new List<InventoryViewModel>();
        public InventoriesView()
        {
            InitializeComponent();
            _LoadcmbFilterBySection();
            _LoadInventories();
        }
        private void _LoadInventories()
        {
            _inventories = AppServices.InventoryService.GetAllInventoriesWithItemAndSectionNames();
            InventoriesDataGrid.ItemsSource = _inventories;
        }
        private void _LoadcmbFilterBySection()
        {
            List<Section> sections = AppServices.SectionService.GetAllSections();
            sections.Insert(0, new Section()
            {
                SectionId = 0,
                Name = "All Sections"
            });
            cmbFilter.ItemsSource = sections;

            cmbFilter.DisplayMemberPath = "Name";
            cmbFilter.SelectedValuePath = "SectionId";
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFilter.SelectedValue == null) return;
            if ((int)cmbFilter.SelectedValue == 0)
            {
                _LoadInventories();
                return;
            }
            else
            { 
                _inventories = AppServices.InventoryService.GetAllItemsInSectionWithItemAndSectionNames((int)cmbFilter.SelectedValue);
                InventoriesDataGrid.ItemsSource= _inventories;
            }

            if(!string.IsNullOrEmpty(txbSearchInventory.Text))
            {
                PerformSearch(txbSearchInventory.Text);
            }

        }

        private System.Windows.Threading.DispatcherTimer _debounceTimer; // timer object to debounce search function

        private void txbSearchInventory_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_debounceTimer == null)
            {
                _debounceTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(3000)};
                _debounceTimer.Tick += (s, args) =>
                {
                    _debounceTimer.Stop();
                    PerformSearch(txbSearchInventory.Text);
                    MessageBox.Show("Search Done");

                };
            }

            _debounceTimer.Stop();
            _debounceTimer.Start();
        }
    
    private void PerformSearch(string query)
        {

            if (string.IsNullOrWhiteSpace(query))
            {
                InventoriesDataGrid.ItemsSource = _inventories;
                return;
            }

            // Filter your existing list
            var filteredList = _inventories.Where(i => i.ItemName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            InventoriesDataGrid.ItemsSource = _inventories;
        }
        
        private void Reset()
        {
            _LoadInventories();
            _LoadcmbFilterBySection();
            txbSearchInventory.Text= string.Empty;
        }
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Reset();
        }
    }
}
