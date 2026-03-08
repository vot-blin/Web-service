namespace WebService.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Director { get; set; }
        public int Year { get; set; }
        public decimal Rating { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
