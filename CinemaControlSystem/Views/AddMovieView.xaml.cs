using System.Windows;
using CinemaManagementApp.ViewModels;

namespace CinemaManagementApp.Views
{
    public partial class AddMovieView : Window
    {
        public AddMovieView()
        {
            InitializeComponent();
            DataContext = new AddMovieViewModel();
        }
    }
}