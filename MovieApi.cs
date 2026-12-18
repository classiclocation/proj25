using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

public static class MovieApi
{
    private static readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

    private static string GetMovieApiKey()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using JsonDocument config = JsonDocument.Parse(File.ReadAllText(path));
            string? key = config.RootElement.GetProperty("MovieApi").GetProperty("ApiKey").GetString();
            if (!string.IsNullOrWhiteSpace(key))
                return key.Trim();
        }
        catch (Exception ex)
        {
            throw new InvalidDataException("Check the API key in the settings file", ex);
        }

        throw new InvalidDataException("Enter your API key in the settings file");
    }

    private static async Task<T> SendApi<T>(string query)
    {
        string key = GetMovieApiKey();
        string url = $"https://api.themoviedb.org/3/{query}&api_key={Uri.EscapeDataString(key)}";
        using HttpResponseMessage response = await client.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new InvalidDataException("Invalid API key");

        if (!response.IsSuccessStatusCode)
            throw new InvalidDataException("TMDb error | Please try again later");

        T? result = await response.Content.ReadFromJsonAsync<T>();
        if (result == null)
            throw new InvalidDataException("TMDb returned no data");

        return result;
    }

    public static string ErrorMessage(Exception error)
    {
        if (error is InvalidDataException)
            return error.Message;
        if (error is TaskCanceledException)
            return "Request timed out | Please try again";
        if (error is HttpRequestException)
            return "Cannot connect to TMDb | Check your internet connection";

        return "Could not read movie data | Please try again";
    }

    public static Task<Movies> GetPopularMovies(int page = 1)
    {
        return SendApi<Movies>($"movie/popular?language=en-US&page={page}");
    }

    public static Task<Movies> GetSimilarMovies(int movieId, int page = 1)
    {
        return SendApi<Movies>($"movie/{movieId}/similar?language=en-US&page={page}");
    }

    public static Task<Movies> GetMoviesByYearAndName(string name, int year, int page = 1)
    {
        return SendApi<Movies>($"search/movie?language=en-US&query={Uri.EscapeDataString(name)}&primary_release_year={year}&page={page}");
    }

    public static Task<Movies> GetMoviesByName(string name, int page = 1)
    {
        return SendApi<Movies>($"search/movie?language=en-US&query={Uri.EscapeDataString(name)}&page={page}");
    }

    public static Task<Movies> GetMoviesByGenre(int genreId, int page = 1)
    {
        return SendApi<Movies>($"discover/movie?language=en-US&with_genres={genreId}&page={page}");
    }

    public static Task<Movie> GetMovieById(int id)
    {
        return SendApi<Movie>($"movie/{id}?language=en-US");
    }

    public static Task<Genres> GetGenreList()
    {
        return SendApi<Genres>("genre/movie/list?language=en-US");
    }
}
