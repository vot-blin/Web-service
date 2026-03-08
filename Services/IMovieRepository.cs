using WebService.Models;
namespace WebService.Services
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie> AddAsync(MovieCreateDto movieDto);
    }
}
