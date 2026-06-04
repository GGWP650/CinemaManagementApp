using System;

namespace CinemaManagementApp.Models
{
    public class SessionDisplay
    {
        public string SessionId { get; set; }
        public string MovieTitle { get; set; }
        public string HallName { get; set; }
        public DateTime DateTime { get; set; }
        public decimal TicketPrice { get; set; }
    }
}