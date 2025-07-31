namespace BookStoreApp.Models
{
    namespace BookStoreApp.Models
    {
        public class Book
        {
            public int Id { get; set; }
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public decimal Price { get; set; }
            public DateTime PublishDate { get; set; }

            public int AuthorId { get; set; }
            public string AuthorName { get; set; } = "";
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = "";
        }
    }

}
