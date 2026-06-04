using Firebase.Database;
using Firebase.Database.Query;
using System.Collections.Generic;
using System.Threading.Tasks;
using CinemaManagementApp.Models;
using System.Linq;

namespace CinemaManagementApp.Repositories
{
    public class SessionRepository
    {
        private readonly FirebaseClient _firebaseClient;

        public SessionRepository()
        {
            _firebaseClient = new FirebaseClient("https://cinema-268f7-default-rtdb.firebaseio.com");
        }

        public async Task<List<Session>> GetSessionsByHallAsync(string hallId)
        {
            var sessions = await _firebaseClient
                .Child("Sessions")
                .OnceAsync<Session>();

            return sessions
                .Where(s => s.Object.HallId == hallId)
                .Select(s =>
                {
                    var session = s.Object;
                    session.SessionId = s.Key;
                    return session;
                })
                .ToList();
        }

        public async Task<Session> GetSessionByIdAsync(string sessionId)
        {
            return await _firebaseClient
                .Child("Sessions")
                .Child(sessionId)
                .OnceSingleAsync<Session>();
        }

        // Добавление сеанса
        public async Task<string> AddSessionAsync(Session session)
        {
            var result = await _firebaseClient
                .Child("Sessions")
                .PostAsync(session);
            return result.Key; // Возвращаем ключ, сгенерированный Firebase
        }

        // Получение всех сеансов
        public async Task<List<Session>> GetSessionsAsync()
        {
            var sessions = await _firebaseClient
                .Child("Sessions")
                .OnceAsync<Session>();

            var sessionList = new List<Session>();
            foreach (var session in sessions)
            {
                var sessionObject = session.Object;
                sessionObject.SessionId = session.Key; // Присваиваем ключ Firebase
                sessionList.Add(sessionObject);
            }

            return sessionList;
        }

        // Обновление сеанса
        public async Task UpdateSessionAsync(string sessionId, Session updatedSession)
        {
            updatedSession.SessionId = sessionId;
            await _firebaseClient
                .Child("Sessions")
                .Child(sessionId)
                .PutAsync(updatedSession);
        }

        // Удаление сеанса
        public async Task DeleteSessionAsync(string sessionId)
        {
            await _firebaseClient
                .Child("Sessions")
                .Child(sessionId)
                .DeleteAsync();
        }
    }
}