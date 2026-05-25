namespace LibraryManagement.API.Models
{
    public class Category
    {
        public Guid Id { get; set; }
        public  string Name { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
