using System.ComponentModel.DataAnnotations;

namespace FactoryDashboard.Models
{
    public class Workstation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]

        public string Code { get; set; } = string.Empty;

        [Range(0, 10000)]
        public int HourlyCapacity { get; set; }

        public WorkstationStatus Status { get; set; } = WorkstationStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum WorkstationStatus
    {
        Active = 1,
        Maintenance = 2,
        Offline = 3
    }
}
