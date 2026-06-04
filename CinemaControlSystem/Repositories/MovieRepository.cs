using Firebase.Database;
using Firebase.Database.Query;
using System.Collections.Generic;
using System.Threading.Tasks;
using CinemaManagementApp.Models;

namespace CinemaManagementApp.Repositories
{
    public class MovieRepository
    {
        private readonly FirebaseClient _firebaseClient;

        public MovieRepository()
        {
            _firebaseClient = new FirebaseClient("https://cinema-268f7-default-rtdb.firebaseio.com");
        }

        // Добавление фильма
        public async Task<string> AddMovieAsync(Movie movie)
        {
            var result = await _firebaseClient
                .Child("Movies")
                .PostAsync(movie);
            return result.Key; // Возвращаем ключ, сгенерированный Firebase
        }

        // Получение всех фильмов
        public async Task<List<Movie>> GetMoviesAsync()
        {
            var movies = await _firebaseClient
                .Child("Movies")
                .OnceAsync<Movie>();

            var movieList = new List<Movie>();
            foreach (var movie in movies)
            {
                var movieObject = movie.Object;
                movieObject.MovieId = movie.Key; // Присваиваем ключ Firebase свойству MovieId
                movieList.Add(movieObject);
            }

            return movieList;
        }

        // Обновление фильма
        public async Task UpdateMovieAsync(string movieId, Movie updatedMovie)
        {
            updatedMovie.MovieId = movieId; // Убедимся, что MovieId сохранен
            await _firebaseClient
                .Child("Movies")
                .Child(movieId)
                .PutAsync(updatedMovie);
        }

        // Удаление фильма
        public async Task DeleteMovieAsync(string movieId)
        {
            await _firebaseClient
                .Child("Movies")
                .Child(movieId)
                .DeleteAsync();
        }
    }
}