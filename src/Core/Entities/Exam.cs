using System.Collections.Generic;

namespace Core.Entities
{
    public class Exam
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public IList<Question>? Questions { get; set; }
    }
}
