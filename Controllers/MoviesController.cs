using Microsoft.AspNetCore.Mvc;
using WebService.Models;
using WebService.Services;
using WebService.Validators;

namespace WebService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _repository;
        private readonly ILogger<MoviesController> _logger;
        public MoviesController(IMovieRepository repository, ILogger<MoviesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
        {
            var movies = await _repository.GetAllAsync();

            return Ok(movies.OrderByDescending(m => m.Year));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetById(int id)
        {
            var movie = await _repository.GetByIdAsync(id);
            if (movie == null)
            {
                _logger.LogWarning("Movie with id {Id} not found", id);
                throw new KeyNotFoundException($"Movie with id {id} not found");
            }
            return  Ok(movie);
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> Create(MovieCreateDto movieDto)
        {
            try
            {
                MovieValidators.Validate(movieDto);
                var movie = await _repository.AddAsync(movieDto);

                // Возвращаем 201 Created с ссылкой на новый ресурс
                return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
            }
            catch(ArgumentException ex) 
            {
                _logger.LogWarning(ex, "Validation failed for movie creation");
                throw;
            }
        }

    }
}
