using LibraryManagement.API.Models;

namespace LibraryManagement.API.DTOs.AuthorDtos
{
    public class AddAuthorDto
    {
        public required string Name { get; set; }
        public required string Bio { get; set; }
    }
}
