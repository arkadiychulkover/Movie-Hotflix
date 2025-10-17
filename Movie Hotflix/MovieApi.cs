using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace Movie_Hotflix
{
    public class MovieApi
    {
        private static async Task<T> SendApi<T>(string query)
        {
            string apiKey = GetMovieApiKey();
            string fullUrl = query + $"&api_key={apiKey}";

            using HttpClient httpClient = new HttpClient();

            HttpResponseMessage responseMessage = await httpClient.GetAsync(fullUrl);

            if (responseMessage.IsSuccessStatusCode)
            {
                var result = await responseMessage.Content.ReadFromJsonAsync<T>();
                return result!;
            }
            else
            {
                string errContent = await responseMessage.Content.ReadAsStringAsync();
                throw new Exception($"HTTP {(int)responseMessage.StatusCode}: {responseMessage.ReasonPhrase}\n{errContent}");
            }
        }

        private static string GetMovieApiKey()
        {
            string path1 = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            string path2 = Path.Combine(AppContext.BaseDirectory, "Config.json");

            string path = File.Exists(path1) ? path1 : path2;

            if (!File.Exists(path))
                throw new FileNotFoundException($"Не найден файл настроек: {path}");

            var json = File.ReadAllText(path);
            using JsonDocument doc = JsonDocument.Parse(json);
            string apiKey = doc.RootElement
                .GetProperty("MovieApi")
                .GetProperty("ApiKey")
                .GetString();

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("API ключ не найден в файле конфигурации.");

            return apiKey;
        }

        public static async Task<Movies> GetPopularMovies(int page = 1)
        {
            return await SendApi<Movies>(
                $"https://api.themoviedb.org/3/movie/popular?language=ru-RU&page={page}&include_adult=true"
            );
        }

        public static async Task<Movies> GetSimilarMovies(int movieId, int page = 1)
        {
            return await SendApi<Movies>(
                $"https://api.themoviedb.org/3/movie/{movieId}/similar?language=ru-RU&page={page}&include_adult=true"
            );
        }

        public static async Task<Movies> GetMoviesByName(string name, int page = 1)
        {
            name = Uri.EscapeDataString(name);
            return await SendApi<Movies>(
                $"https://api.themoviedb.org/3/search/movie?language=ru-RU&query={name}&page={page}&include_adult=false"
            );
        }

        public static async Task<Movies> GetMoviesByYearAndName(string name, int year, int page = 1)
        {
            name = Uri.EscapeDataString(name);
            return await SendApi<Movies>(
                $"https://api.themoviedb.org/3/search/movie?language=ru-RU&query={name}&year={year}&page={page}&include_adult=false"
            );
        }
        
        public static async Task<Movies> GetMoviesByGenre(int genreId, int page = 1)
        {
            return await SendApi<Movies>(
                $"https://api.themoviedb.org/3/discover/movie?with_genres={genreId}&page={page}&include_adult=false&language=ru-RU"
            );
        }

        public static async Task<Movie> GetMovieById(int id)
        {
            return await SendApi<Movie>(
                $"https://api.themoviedb.org/3/movie/{id}?language=ru-RU"
            );
        }

        public static async Task<Genres> GetGenreList()
        {
            return await SendApi<Genres>(
                "https://api.themoviedb.org/3/genre/movie/list?language=ru-RU"
            );
        }
    }
}
