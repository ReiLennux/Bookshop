namespace Books.Presentation.Dtos
{
    public class BookResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }

        public DateTime? PublishDate { get; set; }
        public Guid AuthorBook { get; set; }

    }
}
