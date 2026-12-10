using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FactoryDashboard.ViewModels;

public class ProductionLogCreateViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "required")]
    [Display(Name = "Workstation")]
    public int WorkstationId { get; set; }

    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    [Display(Name = "LogDate")]
    public DateTime LogDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Required")]
    [Range(1, 3, ErrorMessage = "Range")]
    [Display(Name = "Shift")]
    public int Shift { get; set; } = 1;

    [Required(ErrorMessage = "Required")]
    [Range(0, int.MaxValue, ErrorMessage = "Range")]
    [Display(Name = "ProducedUnits")]
    public int ProducedUnits { get; set; }

    [Required(ErrorMessage = "Required")]
    [Range(0, int.MaxValue, ErrorMessage = "Range")]
    [Display(Name = "DefectiveUnits")]
    public int DefectiveUnits { get; set; }

    [Range(0, 10000, ErrorMessage = "Range")]
    [Display(Name = "Temperature")]
    public double? Temperature { get; set; }

    [Range(0, 1000, ErrorMessage = "Range")]
    [Display(Name = "Pressure")]
    public double? Pressure { get; set; }

    [Range(0, 10000, ErrorMessage = "Range")]
    [Display(Name = "MixingTime")]
    public double? MixingTime { get; set; }

    [Range(0, 100000, ErrorMessage = "Range")]
    [Display(Name = "BatchSize")]
    public double? BatchSize { get; set; }

    [Range(0, 100, ErrorMessage = "Range")]
    [Display(Name = "RawMaterialQualityIndex")]
    public double? RawMaterialQualityIndex { get; set; }

    [StringLength(500, ErrorMessage = "StringLength")]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    public List<SelectListItem> Workstations { get; set; } = new();
}