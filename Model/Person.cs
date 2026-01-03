using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string NickName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int AddressPhoneId { get; set; }
        public AddressPhone? AddressPhone { get; set; }
    }
}
