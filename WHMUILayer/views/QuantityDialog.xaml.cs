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

namespace WHMUILayer.views
{
    /// <summary>
    /// Interaction logic for QuantityDialog.xaml
    /// </summary>
    public partial class QuantityDialog : UserControl
    {
        public int Quantity { get;  set; }

        public QuantityDialog()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int qty) && qty > 0)
            { 
                Quantity = qty;
                DialogHost.CloseDialogCommand.Execute(Quantity, null);
            }


        }
    }
}
