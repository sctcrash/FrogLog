using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class UserCertification
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PersonId { get; set; }
        [Required] 
        public int CertificationTypeId { get; set; }
        [Required] 
        public int OrganizationId { get; set; }
        [Required] 
        public DateTime CompletedDate { get; set; }
        public Certification? Certification { get; set; }
        public Organization? Organization { get; set; }  
    }
}
