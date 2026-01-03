using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class DivePersonRelationship
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int DiveId { get; set; }
        [Required]
        public int RelationshipTypeId { get; set; }
        public RelationshipType? RelationshipType { get; set; }
    }
}
