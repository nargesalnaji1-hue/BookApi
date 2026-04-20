namespace BookApi.Dtos
{
    public class AuthorReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class AuthorCreateDto
    {
        public string Name { get; set; } = null!;
    }
}
