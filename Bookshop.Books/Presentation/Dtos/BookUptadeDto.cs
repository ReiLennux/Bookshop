namespace Books.Presentation.Dtos
{
    public class BookUptadeDto
    {
        public Guid BookId { get; set; }
        public string Title { get; set; }
        public DateTime? PublishDate { get; set; }
        public Guid AuthorId { get; set; }
    }
}
