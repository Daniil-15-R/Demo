using System.Windows;
using Demo.Pages;

namespace Demo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Загружаем PartnerPage в Frame
            MainFrame.Navigate(new PartnerPage());
        }
    }
}