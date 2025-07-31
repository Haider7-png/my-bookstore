public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Bio { get; set; } = null!;

    // Navigation
    public required ICollection<Book> Books { get; set; }
}
