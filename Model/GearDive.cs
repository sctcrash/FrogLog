using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class GearDive
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int DiveId { get; set; }
        [Required]
        public int GearId { get; set; }
        [Required]
        public string Image { get; set; } = string.Empty;
        [Required]
        public Gear? Gear { get; set; }
    }
}
