using BookApi.Data;
using BookApi.Dtos;
using BookApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookReadDto>>> GetBooks()
        {
            try
            {
                var books = await _context.Books
                    .Include(b => b.Author)
                    .Select(b => new BookReadDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Year = b.Year,
                        AuthorId = b.AuthorId,
                        AuthorName = b.Author!.Name
                    })
                    .ToListAsync();

                return Ok(books);
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när böcker hämtades.");
            }
        }

        // GET: api/books/1
        [HttpGet("{id}")]
        public async Task<ActionResult<BookReadDto>> GetBook(int id)
        {
            try
            {
                var book = await _context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book == null)
                    return NotFound();

                return Ok(new BookReadDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Year = book.Year,
                    AuthorId = book.AuthorId,
                    AuthorName = book.Author!.Name
                });
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när boken hämtades.");
            }
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<BookReadDto>> CreateBook(BookCreateDto dto)
        {
            try
            {
                var book = new Book
                {
                    Title = dto.Title,
                    Year = dto.Year,
                    AuthorId = dto.AuthorId
                };

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetBook), new { id = book.Id }, new BookReadDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Year = book.Year,
                    AuthorId = book.AuthorId,
                    AuthorName = (await _context.Authors.FindAsync(book.AuthorId))!.Name
                });
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när boken skapades.");
            }
        }

        // PUT: api/books/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, BookUpdateDto dto)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);

                if (book == null)
                    return NotFound();

                book.Title = dto.Title;
                book.Year = dto.Year;
                book.AuthorId = dto.AuthorId;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när boken uppdaterades.");
            }
        }

        // DELETE: api/books/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);

                if (book == null)
                    return NotFound();

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när boken togs bort.");
            }
        }
    }
}
