using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;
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
            ApplyFilters();
        }

        private System.Windows.Threading.DispatcherTimer _debounceTimer; // timer object to debounce search function

        private void txbSearchInventory_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_debounceTimer == null)
            {
                _debounceTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1000) };
                _debounceTimer.Tick += (s, args) =>
                {
                    _debounceTimer.Stop();
                    ApplyFilters();
                };
            }

            _debounceTimer.Stop();
            _debounceTimer.Start();
        }
        private void ApplyFilters()
        {
            // 1. Determine the source list based on selection
            int selectedSectionId = (cmbFilter.SelectedValue != null) ? (int)cmbFilter.SelectedValue : 0;

            // Update local _inventories based on category selection
            if (selectedSectionId == 0)
            {
                _inventories = AppServices.InventoryService.GetAllInventoriesWithItemAndSectionNames();
            }
            else
            {
                _inventories = AppServices.InventoryService.GetAllItemsInSectionWithItemAndSectionNames(selectedSectionId);
            }

            // 2. Filter by search text
            string query = txbSearchInventory.Text;
            var filteredList = _inventories;

            if (!string.IsNullOrWhiteSpace(query))
            {
                filteredList = _inventories
                    .Where(i => i.ItemName != null && i.ItemName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            // 3. Update the Grid
            InventoriesDataGrid.ItemsSource = null; // Force refresh
            InventoriesDataGrid.ItemsSource = filteredList;
        }

        private void Reset()
        {
            _LoadInventories();
            _LoadcmbFilterBySection();
            txbSearchInventory.Text = string.Empty;
        }
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Reset();
        }
    }
}
