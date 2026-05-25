using LibraryManagement.API.Models;

namespace LibraryManagement.API.DTOs.BookDtos
{
    public class UpdateBookDto
    {
        public required string Title { get; set; }
        public decimal Price { get; set; }
        public DateTime PublishDate { get; set; }
        public Guid AuthorId { get; set; }
        public Guid CategoryId { get; set; }
    }
}
