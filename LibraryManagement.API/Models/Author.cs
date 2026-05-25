namespace LibraryManagement.API.Models
{
    public class Author
    {
        public Guid Id { get; set; }
        public  string Name { get; set; }
        public  string Bio { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
