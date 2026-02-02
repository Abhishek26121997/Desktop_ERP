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
    /// Interaction logic for CompanyView.xaml
    /// </summary>
    public partial class CompanyView : Page
    {
        private CompanyViewModel _vm;

        public CompanyView()
        {
            InitializeComponent();
            _vm = new CompanyViewModel();
            DataContext = _vm;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _vm.Save();
        }

        //private void Deactivate_Click(object sender, RoutedEventArgs e)
        //{
        //    _vm.Deactivate();
        //}

        private void Edit_Click(object sender, RoutedEventArgs e)
{
    if (_vm.SelectedCompany == null)
        MessageBox.Show("Please select a company to edit.");
}
    }
}
