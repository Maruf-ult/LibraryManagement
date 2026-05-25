using LibraryManagement.API.Data;
using LibraryManagement.API.DTOs.BookDtos;
using LibraryManagement.API.DTOs.CategoryDtos;
using LibraryManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public readonly LibraryDbContext dbContext;

        public CategoryController(LibraryDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public IActionResult CreateCategory([FromBody] AddCategoryDto request)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name
            };

            dbContext.Categories.Add(category);
            dbContext.SaveChanges();

            var dto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Books = new List<BookDto>()
            };

            return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, dto);

        }

        [HttpGet("{id:guid}")]
        public IActionResult GetCategoryById([FromRoute] Guid id)
        {
            var category = dbContext.Categories.Include(c => c.Books).FirstOrDefault(c => c.Id == id);

            if (category == null) 
                return NotFound();

            var dto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Books = category.Books.Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Price = b.Price,
                    PublishDate = b.PublishDate
                }).ToList()
            };
            return Ok(dto);
        }

        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = dbContext.Categories.Include(c => c.Books).ToList();

            var dto = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Books = c.Books.Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Price = b.Price,
                    PublishDate = b.PublishDate
                }).ToList()
            }).ToList();

            return Ok(dto);
        }

        [HttpPut("{id:guid}")]
        public IActionResult UpdateCategory([FromRoute] Guid id, [FromBody] UpdateCategoryDto request)
        {
            var category = dbContext.Categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            category.Name = request.Name;

            dbContext.SaveChanges();

            var dto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Books = new List<BookDto>()
            };

            return Ok(dto);

        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteCategory([FromRoute] Guid id )
        {
            var category = dbContext.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            dbContext.Categories.Remove(category);
            dbContext.SaveChanges();
            return NoContent();
        }
    }
}
