using LibraryManagement.API.Data;
using LibraryManagement.API.DTOs.AuthorDtos;
using LibraryManagement.API.DTOs.BookDtos;
using LibraryManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;


namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        public readonly LibraryDbContext dbContext;
        public AuthorsController(LibraryDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public IActionResult CreateAuthor([FromBody] AddAuthorDto request)
        {
            var author = new Author
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Bio = request.Bio
            };
            dbContext.Authors.Add(author);
            dbContext.SaveChanges();
            var dto = new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books = new List<BookDto>()
            };

            return CreatedAtAction(nameof(GetAuthorById),new {id = author.Id},dto);

        }


        [HttpGet("{id:guid}")]
        public IActionResult GetAuthorById([FromRoute] Guid id)
        {
            var author = dbContext.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == id);

            if (author == null)
                return NotFound();

            var dto = new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books = author.Books.Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Price = b.Price,
                    PublishDate = b.PublishDate,
                }).ToList()
            };

            return Ok(dto);

        }

        [HttpGet]
        public IActionResult GetAllAuthor()
        {
            var authors = dbContext.Authors.Include(a => a.Books).ToList();

            var dto = authors.Select(author => new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books = author.Books.Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Price = b.Price,
                    PublishDate = b.PublishDate,
                }).ToList()
            }).ToList();

            return Ok(dto);
        }

        [HttpPut("{id:guid}")]

        public IActionResult UpdateAuthor([FromRoute] Guid id, [FromBody] UpdateAuthorDto request)
        {
            var author = dbContext.Authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
                return NotFound();

            author.Name = request.Name;
            author.Bio = request.Bio;
            dbContext.SaveChanges();

            var dto = new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books = new List<BookDto>()
            };
            return Ok(dto);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteAuthor([FromRoute] Guid id)
        {
            var author = dbContext.Authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
                return NotFound();

            dbContext.Authors.Remove(author);
            dbContext.SaveChanges();
            return NoContent();
        }
    }
}
