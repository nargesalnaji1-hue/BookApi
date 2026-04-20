namespace BookApi.Models
{
    public class Book
    {
        public int Id { get; set; }          // Primärnyckel
        public string Title { get; set; } = null!;
        public int Year { get; set; }

        // Foreign key
        public int AuthorId { get; set; }

        // Navigation property
        public Author? Author { get; set; }
    }
}
