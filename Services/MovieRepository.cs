using WebService.Models;
namespace WebService.Services
{
    public class MovieRepository : IMovieRepository
    {
        private readonly List<Movie> _movies;
        private readonly object _lock = new object();
        private int _nextId = 1;
        public MovieRepository()
        {
            _movies = new List<Movie>();
            SeedData();
        }
        public Task<List<Movie>> GetAllAsync()
        {
            return Task.FromResult(_movies.ToList());
        }

        public Task<Movie?> GetByIdAsync(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(movie);
        }

        public Task<Movie> AddAsync(MovieCreateDto movieDto)
        {
            lock (_lock)
            {
                var movie = new Movie
                {
                    Id = _nextId++,
                    Title = movieDto.Title,
                    Director = movieDto.Director,
                    Year = movieDto.Year,
                    Rating = movieDto.Rating,
                    CreatedAt = DateTime.UtcNow
                };

                _movies.Add(movie);
                return Task.FromResult(movie);
            }
        }

        private void SeedData()
        {
            var initialMovies = new[]
            {
                new Movie { Id = _nextId++, Title = "The Shawshank Redemption", Director = "Frank Darabont", Year = 1994, Rating = 9.3m, CreatedAt = DateTime.UtcNow },
                new Movie { Id = _nextId++, Title = "The Godfather", Director = "Francis Ford Coppola", Year = 1972, Rating = 9.2m, CreatedAt = DateTime.UtcNow },
                new Movie { Id = _nextId++, Title = "Pulp Fiction", Director = "Quentin Tarantino", Year = 1994, Rating = 8.9m, CreatedAt = DateTime.UtcNow }
            };
            _movies.AddRange(initialMovies);

        }
    }
}
