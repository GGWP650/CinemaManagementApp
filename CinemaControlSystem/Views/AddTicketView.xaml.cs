using CinemaManagementApp.ViewModels;
using System.Windows;

namespace CinemaManagementApp.Views
{
    public partial class AddTicketView : Window
    {
        public AddTicketView(string sessionId)
        {
            InitializeComponent();
            DataContext = new AddTicketViewModel(sessionId);
        }
    }
}