using DesktopERP.Pages;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DesktopERP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Load default page
            MainFrame.Navigate(new DashboardPage());
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage());
        }

        private void Company_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CompanyView());
        }
        private void Branch_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BranchView());
        }

        private void Party_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PartyView());
        }

        private void Item_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ItemView());
        }

        private void Sales_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SalesView());
        }

        private void Receipt_Click(object sender, RoutedEventArgs e) 
        {
            MainFrame.Navigate(new ReceiptView());
        }

        private void Report_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ReportView());
        }
    }
}