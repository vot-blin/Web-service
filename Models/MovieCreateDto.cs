namespace WebService.Models
{
    public class MovieCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Rating { get; set; }
    }
}
