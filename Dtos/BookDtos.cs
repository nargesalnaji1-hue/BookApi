namespace BookApi.Dtos
{
    public class BookReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int Year { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = null!;
    }

    public class BookCreateDto
    {
        public string Title { get; set; } = null!;
        public int Year { get; set; }
        public int AuthorId { get; set; }
    }

    public class BookUpdateDto
    {
        public string Title { get; set; } = null!;
        public int Year { get; set; }
        public int AuthorId { get; set; }
    }
}
