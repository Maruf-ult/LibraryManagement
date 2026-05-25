using LibraryManagement.API.DTOs.BookDtos;
using LibraryManagement.API.Models;

namespace LibraryManagement.API.DTOs.CategoryDtos
{
    public class CategoryDto
    {

        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<BookDto> Books { get; set; } = new List<BookDto>();
    }
}
