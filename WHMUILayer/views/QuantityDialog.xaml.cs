using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;
using static WHMUILayer.views.CreateOrderView;

namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for QuantityDialog.xaml
    /// </summary>
    public partial class QuantityDialog : UserControl
    {
        public QuantityDialog()
        {
            InitializeComponent();
        }
        stPriceAndQuantity st1 = new stPriceAndQuantity();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int qty) && qty > 0 && double.TryParse(txtUnitPrice.Text, out double price) && price > 0)
            {

                st1.quantity = qty;
                st1.price = price;
                DialogHost.CloseDialogCommand.Execute(st1, null);
            }
        }
        private void _RefreshTotal(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int qty) && qty > 0 && double.TryParse(txtUnitPrice.Text, out double price) && price > 0)
            {
                double total = qty * price;
                txtTotal.Text = "Total : " + total.ToString();
            }
        }
    }
}
