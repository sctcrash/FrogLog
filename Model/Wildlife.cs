using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Wildlife
    {
        [Key]
        public int Id { get; set; }
        [Required]
        string Name { get; set; } = string.Empty;
        [Required]
        public string Image { get; set; } = string.Empty;
        [Required]
        public WildlifeCategory? WildlifeCategory { get; set; }
    }
}
