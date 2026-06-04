using System.Windows;
using CinemaManagementApp.ViewModels;

namespace CinemaManagementApp.Views
{
    public partial class HallsView : Window
    {
        public HallsView()
        {
            InitializeComponent();
            DataContext = new HallsViewModel();
        }
    }
}