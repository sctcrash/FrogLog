using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class UserRelationship
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int PersonId { get; set; }
        public int RelationShipTypeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastLogon { get; set; }
        public DateTime LastModified { get; set; }
    }
}
