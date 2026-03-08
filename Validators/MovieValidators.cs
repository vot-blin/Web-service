using WebService.Models;

namespace WebService.Validators
{
    public class MovieValidators
    {
        public static void Validate(MovieCreateDto movie)
        {
            var errors = new List<string>();
            if (string.IsNullOrEmpty(movie.Title))
                errors.Add("Title is required");
            else if (movie.Title.Length > 200)
                errors.Add("Title cannot exceed 200 characters");

            if (string.IsNullOrWhiteSpace(movie.Director))
                errors.Add("Director is required");

            var currentYear = DateTime.UtcNow.Year;
            if (movie.Year < 1888 || movie.Year > currentYear + 1)
                errors.Add($"Year must be between 1888 and {currentYear + 1}");
            if (movie.Rating < 0 || movie.Rating > 10)
                errors.Add("Rating must be between 0 and 10");
            if (errors.Any())
                throw new ArgumentException(string.Join("; ", errors));
        }
    }
}
