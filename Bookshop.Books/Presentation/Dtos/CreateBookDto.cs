namespace Books.Presentation.Dtos
{
    public class CreateBookDto
    {
        public string Title { get; set; }
        public DateTime? PublishDate { get; set; }
        public Guid AuthorBook { get; set; }

        string? SagaId { get; set; }

    }
}
