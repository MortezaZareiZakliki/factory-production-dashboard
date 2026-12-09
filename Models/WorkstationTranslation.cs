using FactoryDashboard.Models;
using System.ComponentModel.DataAnnotations;

namespace FactoryDashboard.Models;

public class WorkstationTranslation
{
    public int Id { get; set; }

    public int WorkstationId { get; set; }
    public Workstation? Workstation { get; set; }

    [Required]
    [StringLength(5)] // مثل "fa", "en", "ar"
    public string LanguageCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}