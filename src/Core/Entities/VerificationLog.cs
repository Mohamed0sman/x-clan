using System;

namespace Core.Entities
{
    public class VerificationLog
    {
        public int Id { get; set; }
        public int CertificateId { get; set; }
        public DateTime VerifiedAt { get; set; }
        public string? VerifiedBy { get; set; }
    }
}
