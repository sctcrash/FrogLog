using System.ComponentModel.DataAnnotations;

namespace FrogLog.Model
{
    public class Organization
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int OrganizationTypeId { get; set; }
        public LookupType? OrganizationType { get; set; }
        public int AddressPhoneId { get; set; }
        public AddressPhone? AddressPhone { get; set; }
    }
}
