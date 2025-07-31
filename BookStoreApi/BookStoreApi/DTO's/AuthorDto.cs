namespace BookStoreApi.DTO_s
{
    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Bio { get; set; } = string.Empty;
    }
}
