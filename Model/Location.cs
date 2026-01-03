using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Location
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string Coordinates { get; set; } = string.Empty;
        public State? State { get; set; }
        public Country? Country { get; set; }
    }
}
