using System.ComponentModel.DataAnnotations;

namespace FrogLog.Model
{
    public class AddressPhone
    {
        [Key] 
        public int Id { get; set; }
        public string Phone1 { get; set; } = string.Empty;
        public string Phone2 { get; set; } = string.Empty;
        public int Phone1Type { get; set; }
        public int Phone2Type { get; set; }
        public string Address1 { get; set; } = string.Empty;
        public string Address2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string Zip { get; set; } = string.Empty;
    }
}
