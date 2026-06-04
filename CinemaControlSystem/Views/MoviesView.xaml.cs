using System.Windows;
using CinemaManagementApp.ViewModels;

namespace CinemaManagementApp.Views
{
    public partial class MoviesView : Window
    {
        public MoviesView()
        {
            InitializeComponent();
            DataContext = new MoviesViewModel();
        }
    }
}