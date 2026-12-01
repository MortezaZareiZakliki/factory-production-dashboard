using FactoryDashboard.Models;

namespace FactoryDashboard.ViewModels;

public class ProductionLogListViewModel
{
    public List<ProductionLog> Logs { get; set; } = new();
    public List<Workstation> Workstations { get; set; } = new();

    public int? FilterWorkstationId { get; set; }
    public DateTime? FilterFromDate { get; set; }
    public DateTime? FilterToDate { get; set; }

    public int TotalProduced { get; set; }
    public int TotalDefective { get; set; }

    public decimal TotalDefectRate => TotalProduced > 0
        ? (decimal)TotalDefective / TotalProduced * 100
        : 0m;
}