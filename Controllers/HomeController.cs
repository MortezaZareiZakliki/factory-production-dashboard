using FactoryDashboard.Data;
using FactoryDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FactoryDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        // ===== API: Dashboard summary =====
        [HttpGet]
        public async Task<IActionResult> GetDashboardData() 
        {
            var today = DateTime.Today;
            var last7Days = today.AddDays(-6);

            // Summary
            var totalWorkstations = await _context.Workstations.CountAsync();
            var activeWorkstations = await _context.Workstations.CountAsync(w => w.Status == WorkstationStatus.Active);

            var todayLogs = await _context.ProductionLogs.Where(p => p.LogDate == today).ToListAsync();

            var totalProducedToday = todayLogs.Sum(p => p.ProducedUnits);
            var totalDefectiveToday = todayLogs.Sum(p => p.DefectiveUnits);
            var defectRateToday = totalProducedToday > 0 ? (decimal)totalDefectiveToday / totalProducedToday * 100 : 0m;

            // Last 7 days chart data — group in DB, format in memory
            var dailyDataRaw = await _context.ProductionLogs
                .Where(p => p.LogDate >= last7Days)
                .GroupBy(p => p.LogDate)
                .Select(g => new
                {
                    Date = g.Key,                         
                    Produced = g.Sum(x => x.ProducedUnits),
                    Defective = g.Sum(x => x.DefectiveUnits)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();                         

            var dailyData = dailyDataRaw.Select(d => new
            {
                Date = d.Date.ToString("yyyy-MM-dd"),  
                d.Produced,
                d.Defective
            }).ToList();

            // Per-workstation summary (today)
            var workstationSummary = await _context.ProductionLogs.Where(p => p.LogDate == today)
                .GroupBy(p => p.WorkstationId)
                .Select(g => new
                {
                    WorkstationId = g.Key,
                    Produced = g.Sum(x => x.ProducedUnits),
                    Defective = g.Sum(x => x.DefectiveUnits)
                })
                .ToListAsync();

            var workstationNames = await _context.Workstations.ToDictionaryAsync(w => w.Id, w => w.Name);

            var perWorkstation = workstationSummary.Select(w => new
            {
                Name = workstationNames.GetValueOrDefault(w.WorkstationId, $"#{w.WorkstationId}"),
                Produced = w.Produced,
                Defective = w.Defective,
                DefectRate = w.Produced > 0 ? Math.Round((decimal)w.Defective / w.Produced * 100, 2) : 0m
            }).ToList();

            return Json(new
            {
                summary = new
                {
                    totalWorkstations,
                    activeWorkstations,
                    totalProducedToday,
                    totalDefectiveToday,
                    defectRateToday = Math.Round(defectRateToday, 2)
                },
                dailyData,
                perWorkstation
            });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
