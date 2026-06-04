using Firebase.Database;
using Firebase.Database.Query;
using System.Collections.Generic;
using System.Threading.Tasks;
using CinemaManagementApp.Models;

namespace CinemaManagementApp.Repositories
{
    public class HallRepository
    {
        private readonly FirebaseClient _firebaseClient;

        public HallRepository()
        {
            _firebaseClient = new FirebaseClient("https://cinema-268f7-default-rtdb.firebaseio.com");
        }

        // Добавление зала
        public async Task<string> AddHallAsync(Hall hall)
        {
            var result = await _firebaseClient
                .Child("Halls")
                .PostAsync(hall);
            return result.Key; // Возвращаем ключ, сгенерированный Firebase
        }

        // Получение всех залов
        public async Task<List<Hall>> GetHallsAsync()
        {
            var halls = await _firebaseClient
                .Child("Halls")
                .OnceAsync<Hall>();

            var hallList = new List<Hall>();
            foreach (var hall in halls)
            {
                var hallObject = hall.Object;
                hallObject.HallId = hall.Key; // Присваиваем ключ Firebase свойству HallId
                hallList.Add(hallObject);
            }

            return hallList;
        }

        // Обновление зала
        public async Task UpdateHallAsync(string hallId, Hall updatedHall)
        {
            updatedHall.HallId = hallId; // Убедимся, что HallId сохранен
            await _firebaseClient
                .Child("Halls")
                .Child(hallId)
                .PutAsync(updatedHall);
        }

        // Удаление зала
        public async Task DeleteHallAsync(string hallId)
        {
            await _firebaseClient
                .Child("Halls")
                .Child(hallId)
                .DeleteAsync();
        }

        public async Task<Hall> GetHallByIdAsync(string hallId)
        {
            return await _firebaseClient
                .Child("Halls")
                .Child(hallId)
                .OnceSingleAsync<Hall>();
        }
    }
}