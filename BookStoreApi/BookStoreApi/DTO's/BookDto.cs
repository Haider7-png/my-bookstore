namespace BookStoreApi.DTO_s
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime PublishDate { get; set; }

        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public string AuthorName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
    }
}
