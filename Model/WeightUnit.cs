using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class WeightUnit
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
