using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class LookupType
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int TypeId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int Description { get; set; }
    }
}
