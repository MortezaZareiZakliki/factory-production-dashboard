using FactoryDashboard.Models;
using System.ComponentModel.DataAnnotations;

namespace FactoryDashboard.ViewModels;

public class WorkstationCreateViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Required")]
    [StringLength(50, ErrorMessage = "StringLength")]
    public string Code { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "Range")]
    public int HourlyCapacity { get; set; }

    public WorkstationStatus Status { get; set; } = WorkstationStatus.Active;

    [Required(ErrorMessage = "Required")]
    [StringLength(100, ErrorMessage = "StringLength")]
    public string Name { get; set; } = string.Empty;

    public List<TranslationItem> Translations { get; set; } = new();
}
public class TranslationItem
{
    public string LanguageCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsCurrentLanguage { get; set; }
}