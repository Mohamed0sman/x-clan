using System.Collections.Generic;

namespace Core.Entities
{
    public class Section
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public IList<Chapter>? Chapters { get; set; }
    }
}
