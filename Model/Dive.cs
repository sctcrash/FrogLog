using System.ComponentModel.DataAnnotations;
namespace FrogLog.Model
{
    public class Dive
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public DateTime DiveDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public int LocationId { get; set; }
        public double DiveTime { get; set; }
        public double MinDepth { get; set; }
        public double MaxDepth { get; set; }
        public double AverageDepth { get; set; }
        public double MinTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public double AirTemperature { get; set; }
        public double Visibility { get; set; }
        public double Weight { get; set; }
        public int WeightUnitTypeId { get; set; }
        public int ConfigurationTypeId { get; set; }
        public int CylinderTypeId { get; set; }
        public double PressureStart { get; set; }
        public double PressureEnd { get; set; }
        public int PressureTypeId { get; set; }
        public double Volume { get; set; }
        public int VolumeTypeId { get; set; }
        public bool IsDecompression { get; set; }
        public int Rating { get; set; }
        public int EntryTypeId { get; set; }
        public int CurrentTypeId { get; set; }
        public int WeatherTypeId { get; set; }
        public int WaterTypeId { get; set; }
        public int SurfaceTypeId { get; set; }
        public int OrganizationId { get; set; }
        public Location? Location { get; set; }
        public Organization? Organization { get; set; }
        public LookupType? ConfigurationType { get; set; }
        public LookupType? CylinderType { get; set; }
        public LookupType? EntryType { get; set; }
        public LookupType? CurrentType { get; set; }
        public LookupType? WeatherType { get; set; }
        public LookupType? WaterType { get; set; }
        public LookupType? SurfaceType { get; set; }
    }
}


