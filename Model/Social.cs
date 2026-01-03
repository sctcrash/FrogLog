using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Social
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PersonId { get; set; }
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public int OrganizationId { get; set; }
        public Organization? Organization { get; set; }
    }
}
