using OrchidaTaxInoiceSender.ViewModel;
using System.Windows;

namespace OrchidaTaxInoiceSender
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); 
            DataContext = new InvoiceViewModel();
        }
    }
}
