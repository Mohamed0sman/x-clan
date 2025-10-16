namespace Core.Entities
{
    public class Chapter
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int ChapterType { get; set; }
    }
}
