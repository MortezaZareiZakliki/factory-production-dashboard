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

    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    [Display(Name = "LogDate")]
    public DateTime LogDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Required")]
    [Range(1, 3, ErrorMessage = "Range")]
    [Display(Name = "Shift")]
    public int Shift { get; set; }   // 1=Morning, 2=Evening, 3=Night

    [Required(ErrorMessage = "Required")]
    [Range(0, int.MaxValue, ErrorMessage = "Range")]
    [Display(Name = "ProducedUnits")]
    public int ProducedUnits { get; set; }

    [Required(ErrorMessage = "Required")]
    [Range(0, int.MaxValue, ErrorMessage = "Range")]
    [Display(Name = "DefectiveUnits")]
    public int DefectiveUnits { get; set; }

    [StringLength(500, ErrorMessage = "StringLength")]
    [Display(Name = "Notes")]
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

    public double? Temperature { get; set; }
    public double? Pressure { get; set; }
    public double? MixingTime { get; set; }
    public double? BatchSize { get; set; }
    public double? RawMaterialQualityIndex { get; set; }
}