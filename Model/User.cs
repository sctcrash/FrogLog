using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PersonId { get; set; }
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public DateTime CreatedDate { get; set; }
        [Required]
        public DateTime LastLogon { get; set; }
        [Required]
        public DateTime LastModified { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public bool IsLocked { get; set; }
    }
}
