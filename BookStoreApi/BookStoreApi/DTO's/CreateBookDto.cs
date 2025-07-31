public class CreateBookDto
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime PublishDate { get; set; }
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
}
