using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FactoryDashboard.ViewModels;

public class ProductionLogCreateViewModel
{
    [Required(ErrorMessage = "Workstation is required")]
    [Display(Name = "Workstation")]
    public int WorkstationId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime LogDate { get; set; } = DateTime.Today;

    [Required]
    [Range(1, 3, ErrorMessage = "Shift must be 1 (Morning), 2 (Evening), or 3 (Night)")]
    public int Shift { get; set; } = 1;

    [Required]
    [Range(0, int.MaxValue)]
    [Display(Name = "Produced Units")]
    public int ProducedUnits { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    [Display(Name = "Defective Units")]
    public int DefectiveUnits { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public List<SelectListItem> Workstations { get; set; } = new();
}