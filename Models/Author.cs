namespace BookApi.Models
{
    public class Author
    {
        public int Id { get; set; }          // Primärnyckel
        public string Name { get; set; } = null!;

        // Navigation property (en författare har många böcker)
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
