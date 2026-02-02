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
    /// Interaction logic for ReceiptView.xaml
    /// </summary>
    public partial class ReceiptView : Page
    {
        private ReceiptViewModel vm;

        public ReceiptView()
        {
            InitializeComponent();
            vm = new ReceiptViewModel();
            DataContext = vm;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                vm.SaveReceipt();
                MessageBox.Show("Receipt Saved Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
