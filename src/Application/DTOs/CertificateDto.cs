using System;

namespace Application.DTOs
{
    public class CertificateDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
