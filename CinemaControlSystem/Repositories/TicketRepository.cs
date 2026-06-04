using Firebase.Database;
using Firebase.Database.Query;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CinemaManagementApp.Models;

namespace CinemaManagementApp.Repositories
{
    public class TicketRepository
    {
        private readonly FirebaseClient _firebaseClient;

        public TicketRepository()
        {
            _firebaseClient = new FirebaseClient("https://cinema-268f7-default-rtdb.firebaseio.com");
        }

        public async Task<string> AddTicketAsync(Ticket ticket)
        {
            // Проверка на дублирование места
            var existingTickets = await GetTicketsBySessionAsync(ticket.SessionId);
            if (existingTickets.Any(t => t.SeatNumber == ticket.SeatNumber))
            {
                throw new System.Exception($"Место {ticket.SeatNumber} уже занято!");
            }

            var result = await _firebaseClient
                .Child("Tickets")
                .PostAsync(ticket);

            ticket.TicketId = result.Key;
            return result.Key;
        }

        public async Task<List<Ticket>> GetTicketsBySessionAsync(string sessionId)
        {
            var tickets = await _firebaseClient
                .Child("Tickets")
                .OnceAsync<Ticket>();

            return tickets
                .Where(t => t.Object.SessionId == sessionId)
                .Select(t =>
                {
                    var ticket = t.Object;
                    ticket.TicketId = t.Key;
                    return ticket;
                })
                .ToList();
        }

        public async Task DeleteTicketAsync(string ticketId)
        {
            await _firebaseClient
                .Child("Tickets")
                .Child(ticketId)
                .DeleteAsync();
        }
    }
}