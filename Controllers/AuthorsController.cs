using BookApi.Data;
using BookApi.Dtos;
using BookApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorReadDto>>> GetAuthors()
        {
            try
            {
                var authors = await _context.Authors
                    .Select(a => new AuthorReadDto
                    {
                        Id = a.Id,
                        Name = a.Name
                    })
                    .ToListAsync();

                return Ok(authors);
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när författare hämtades.");
            }
        }

        // GET: api/authors/1
        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorReadDto>> GetAuthor(int id)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);

                if (author == null)
                    return NotFound();

                return Ok(new AuthorReadDto
                {
                    Id = author.Id,
                    Name = author.Name
                });
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när författaren hämtades.");
            }
        }

        // POST: api/authors
        [HttpPost]
        public async Task<ActionResult<AuthorReadDto>> CreateAuthor(AuthorCreateDto dto)
        {
            try
            {
                var author = new Author
                {
                    Name = dto.Name
                };

                _context.Authors.Add(author);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, new AuthorReadDto
                {
                    Id = author.Id,
                    Name = author.Name
                });
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när författaren skapades.");
            }
        }

        // DELETE: api/authors/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);

                if (author == null)
                    return NotFound();

                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Ett fel uppstod när författaren togs bort.");
            }
        }
    }
}
