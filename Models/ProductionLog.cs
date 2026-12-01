using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryDashboard.Models;

public class ProductionLog
{
    public int Id { get; set; }

    [Required]
    public int WorkstationId { get; set; }

    [ForeignKey(nameof(WorkstationId))]
    public Workstation? Workstation { get; set; }

    [Required]
    public DateTime LogDate { get; set; } = DateTime.Today;

    [Range(1, 24)]
    public int Shift { get; set; }   // 1=Morning, 2=Evening, 3=Night

    [Range(0, int.MaxValue)]
    public int ProducedUnits { get; set; }

    [Range(0, int.MaxValue)]
    public int DefectiveUnits { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Computed properties
    [NotMapped]
    public int GoodUnits => ProducedUnits - DefectiveUnits;

    [NotMapped]
    public decimal DefectRate => ProducedUnits > 0
        ? (decimal)DefectiveUnits / ProducedUnits * 100
        : 0m;

    [NotMapped]
    public string ShiftName => Shift switch
    {
        1 => "Morning",
        2 => "Evening",
        3 => "Night",
        _ => "Unknown"
    };
}