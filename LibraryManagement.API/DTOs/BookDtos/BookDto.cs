using LibraryManagement.API.Models;

namespace LibraryManagement.API.DTOs.BookDtos
{
    public class BookDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public DateTime PublishDate { get; set; }
        public string? AuthorName { get; set; }
        public string? CategoryName { get; set; }
    }
}
