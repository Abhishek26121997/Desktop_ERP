using DesktopERP.Models;
using DesktopERP.ViewsModel;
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

namespace DesktopERP.Pages
{
    /// <summary>
    /// Interaction logic for SalesView.xaml
    /// </summary>
    public partial class SalesView : Page
    {
        private SalesViewModel vm = new();

        public SalesView()
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (vm.SelectedItem == null)
            {
                MessageBox.Show("Please select an item");
                return;
            }

            vm.AddItem(vm.SelectedItem, vm.Quantity);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            vm.SaveInvoice();
            MessageBox.Show("Invoice Saved");
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (vm.Invoice == null || vm.Invoice.InvoiceId == 0)
            {
                MessageBox.Show("No invoice selected");
                return;
            }

            if (MessageBox.Show("Cancel this invoice?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                vm.CancelSelectedInvoice(vm.Invoice.InvoiceId);
                MessageBox.Show("Invoice cancelled");
            }
        }
    }
}
