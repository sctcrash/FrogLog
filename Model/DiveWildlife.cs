using System.ComponentModel.DataAnnotations;

namespace FrogLog.Model
{
    public class DiveWildlife
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int DiveId { get; set; }
        [Required]
        public int WildLifeId { get; set; }
        public Wildlife? Wildlife { get; set; }
    }
}
