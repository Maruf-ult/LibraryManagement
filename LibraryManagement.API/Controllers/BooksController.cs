using LibraryManagement.API.Data;
using LibraryManagement.API.DTOs.BookDtos;
using LibraryManagement.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        public readonly LibraryDbContext dbContext;

        public BooksController(LibraryDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetBookById([FromRoute] Guid id)
        {
            var book = dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();
            var dto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Price = book.Price,
                PublishDate = book.PublishDate,
                AuthorName = book?.Author?.Name,
                CategoryName = book?.Category?.Name
            };
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult CreateBook([FromBody] AddBookDto request)
        {

            var author = dbContext.Authors.FirstOrDefault(a => a.Id == request.AuthorId);

            if(author == null)
                return BadRequest("Invalid author Id");

            var category = dbContext.Categories.FirstOrDefault(c => c.Id == request.CategoryId);
            if(category == null)
                return BadRequest("Invalid category Id");


            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Price = request.Price,
                PublishDate = request.PublishDate,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                Category = category,
                Author = author
            };

            dbContext.Books.Add(book);
            dbContext.SaveChanges();

            var dto = new BookDto
            {
                Id = book.Id,
                Title = request.Title,
                Price = request.Price,
                PublishDate = request.PublishDate,
                AuthorName = book?.Author?.Name,
                CategoryName = book?.Category?.Name
            };

            return CreatedAtAction(nameof(GetBookById), new { id = book?.Id }, dto);

        }

        [HttpGet]
        public IActionResult GetAllBook()
        {
            var books = dbContext.Books.ToList();

            var dtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Price = b.Price,
                PublishDate = b.PublishDate,
                AuthorName = b?.Author?.Name,
                CategoryName = b?.Category?.Name
            }).ToList();

            return Ok(dtos);
        }

        [HttpPut("{id:guid}")]
        public IActionResult UpdateBook([FromRoute] Guid id, [FromBody] UpdateBookDto request)
        {
            var book = dbContext.Books.Include(b => b.Author).Include(b => b.Category).FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            if(!dbContext.Authors.Any(a => a.Id == request.AuthorId))
                return BadRequest("Invalid author Id");

            if(!dbContext.Categories.Any(c => c.Id == request.CategoryId))
                return BadRequest("Invalid category Id");

            book.Title = request.Title;
            book.Price = request.Price;
            book.PublishDate = request.PublishDate;
            book.AuthorId = request.AuthorId;
            book.CategoryId = request.CategoryId;

            dbContext.SaveChanges();

            var dto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Price = book.Price,
                PublishDate = book.PublishDate,
                AuthorName = book.Author?.Name,
                CategoryName = book.Category?.Name
            };

            return Ok(dto);

        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteBook([FromRoute] Guid id){
            var book = dbContext.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();
            dbContext.Books.Remove(book);
            dbContext.SaveChanges();
            return NoContent();
        }

    }
}
