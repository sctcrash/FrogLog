using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class State
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Abbreviation { get; set; } = string.Empty;

    }
}
