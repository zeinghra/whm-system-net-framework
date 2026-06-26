using System;
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemBLL;

namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for AddItemDialog.xaml
    /// </summary>
    public partial class AddItemDialog : UserControl
    {
        private Item _existingItem;
        private bool _isEditMode = false;

        // Constructor for ADD mode
        public AddItemDialog()
        {
            InitializeComponent();
            _isEditMode = false;
            txtTitle.Text = "Add New Item";
            LoadDropdownData();
        }

        // Constructor for UPDATE mode
        public AddItemDialog(Item itemToEdit)
        {
            InitializeComponent();
            _existingItem = itemToEdit;
            _isEditMode = true;
            txtTitle.Text = "Update Item Info";

            LoadDropdownData();
            FillFormFields();
        }

        private void LoadDropdownData()
        {
            // TODO: Connect this to service layer lists.

            cmbCategory.ItemsSource = AppServices.CategoryService.GetCategories();
            cmbSupplier.ItemsSource = AppServices.SupplierService.GetAllSuppliers();

            cmbCategory.DisplayMemberPath = "CategoryName";
            cmbCategory.SelectedValuePath = "CategoryId";

            cmbSupplier.DisplayMemberPath = "FullName";
            cmbSupplier.SelectedValuePath = "SupplierId";

        }

        private void FillFormFields()
        {
            if (_existingItem == null) return;

            txtName.Text = _existingItem.Name;
            txtDescription.Text = _existingItem.Description;
            txtUnit.Text = _existingItem.Unit;
            txtReorderLevel.Text = _existingItem.ReorderLevel.ToString();
            cmbCategory.SelectedValue = _existingItem.CategoryId;
            cmbSupplier.SelectedValue = _existingItem.SupplierId;
            chkIsActive.IsChecked = _existingItem.IsActive;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Basic Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Item Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int.TryParse(txtReorderLevel.Text, out int reorderLevel);

            ItemDialogResult result=new ItemDialogResult();//we pass this dto for knowing update or add

            // 2. Build or Update the Item Object 
            Item resultItem = _isEditMode ? _existingItem : new Item(); 

            resultItem.Name = txtName.Text;
            resultItem.Description = txtDescription.Text;
            resultItem.Unit = txtUnit.Text;
            resultItem.ReorderLevel = reorderLevel;
            resultItem.CategoryId = Convert.ToInt32(cmbCategory.SelectedValue);
            resultItem.SupplierId = Convert.ToInt32(cmbSupplier.SelectedValue);
            resultItem.IsActive = chkIsActive.IsChecked ?? false;

            result.item= resultItem;
            result.IsEditMode = _isEditMode;

            // 3. Close dialog and pass the completed item back out
            DialogHost.Close("AddItemDialog", result);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Close dialog and return null (action aborted)
            DialogHost.Close("AddItemDialog", null);
        }
    }
}
