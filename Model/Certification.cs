using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Certification
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PersonId { get; set; }
        public int CertificationTypeId { get; set; }
        public int OrganizationId { get; set; }
        public DateTime CompletedDate { get; set; }
        public CertificationType? CertificationType { get; set; }
    }
}
