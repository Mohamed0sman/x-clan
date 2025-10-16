using System;

namespace Core.Entities
{
    public class Certificate
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
