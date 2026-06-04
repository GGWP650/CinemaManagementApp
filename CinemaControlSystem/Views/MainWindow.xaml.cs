using CinemaManagementApp.ViewModels;
using System.Windows;

namespace CinemaManagementApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}