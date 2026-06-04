using CinemaManagementApp.ViewModels;
using System.Windows;

namespace CinemaManagementApp.Views
{
    public partial class TicketsView : Window
    {
        public TicketsView(string sessionId)
        {
            InitializeComponent();
            DataContext = new TicketsViewModel(sessionId);
        }
    }
}