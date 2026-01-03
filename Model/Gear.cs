using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Gear
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string GearTypeId { get; set; } = string.Empty;
        [Required]
        public string PersonId { get; set; } = string.Empty;
        [Required]
        public string OrganizationId { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public GearType? GearType { get; set; }
        public Organization? Organization { get; set; }
    }
}
