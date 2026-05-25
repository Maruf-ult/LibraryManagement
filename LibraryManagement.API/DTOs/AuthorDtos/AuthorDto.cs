using LibraryManagement.API.DTOs.BookDtos;

namespace LibraryManagement.API.DTOs.AuthorDtos
{
    public class AuthorDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public List<BookDto> Books { get; set; } = new List<BookDto>();
    }
}
