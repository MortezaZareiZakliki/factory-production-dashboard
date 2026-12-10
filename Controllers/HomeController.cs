using FactoryDashboard.Data;
using FactoryDashboard.Models;
using FactoryDashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FactoryDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        private readonly IAiServiceClient _aiServiceClient;

        public HomeController(AppDbContext context, ILogger<HomeController> logger, IAiServiceClient aiServiceClient)
        {
            _context = context;
            _logger = logger;
            _aiServiceClient = aiServiceClient;
        }

        [Authorize]
        public IActionResult Index()
        {
            return View();
        }

        // ===== API: Dashboard summary =====
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetDashboardData() 
        {
            var today = DateTime.Today;
            var last7Days = today.AddDays(-6);

            // Summary
            var totalWorkstations = await _context.Workstations.CountAsync();
            var activeWorkstations = await _context.Workstations.CountAsync(w => w.Status == WorkstationStatus.Active);

            var todayLogs = await _context.ProductionLogs
                .Include(p => p.Workstation)
                .ThenInclude(w => w!.Translations)
                .Where(p => p.LogDate == today)
                .ToListAsync();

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

        // ===== API: OEE Report =====
        [HttpGet]
        public async Task<IActionResult> GetOeeReport(DateTime? fromDate, DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;

            var logs = await _context.ProductionLogs
                .Include(p => p.Workstation)
                .ThenInclude(w => w!.Translations)
                .Where(p => p.LogDate >= from && p.LogDate <= to)
                .ToListAsync();

            // Group by workstation
            var oeeData = logs
                .GroupBy(l => l.WorkstationId)
                .Select(g =>
                {
                    var workstation = g.First().Workstation;
                    var produced = g.Sum(x => x.ProducedUnits);
                    var defective = g.Sum(x => x.DefectiveUnits);
                    var good = produced - defective;

                    // Assumptions:
                    // - Shift = 8 hours
                    // - Availability = 100% (we don't track downtime yet)
                    var shiftHours = 8m;
                    var plannedHours = g.Count() * shiftHours;
                    var idealProduction = (workstation?.HourlyCapacity ?? 0) * plannedHours;

                    var availability = 1.0m;   // assume 100%
                    var performance = idealProduction > 0 ? (decimal)produced / idealProduction : 0m;
                    var quality = produced > 0 ? (decimal)good / produced : 0m;

                    if (performance > 1m) performance = 1m;   // cap at 100%

                    var oee = availability * performance * quality;

                    return new
                    {
                        WorkstationId = g.Key,
                        WorkstationName = workstation?.Name ?? $"#{g.Key}",
                        Produced = produced,
                        Defective = defective,
                        Good = good,
                        Availability = Math.Round(availability * 100, 2),
                        Performance = Math.Round(performance * 100, 2),
                        Quality = Math.Round(quality * 100, 2),
                        Oee = Math.Round(oee * 100, 2)
                    };
                })
                .OrderByDescending(x => x.Oee)
                .ToList();

            // Overall OEE
            var totalProduced = logs.Sum(l => l.ProducedUnits);
            var totalDefective = logs.Sum(l => l.DefectiveUnits);
            var totalGood = totalProduced - totalDefective;
            var overallQuality = totalProduced > 0 ? (decimal)totalGood / totalProduced : 0m;

            return Json(new
            {
                fromDate = from.ToString("yyyy-MM-dd"),
                toDate = to.ToString("yyyy-MM-dd"),
                oeeData,
                overall = new
                {
                    TotalProduced = totalProduced,
                    TotalDefective = totalDefective,
                    TotalGood = totalGood,
                    OverallQuality = Math.Round(overallQuality * 100, 2)
                }
            });
        }

        public IActionResult OeeReport()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetQualityPrediction()
        {
            var latest = await _context.ProductionLogs
                .Where(l => l.Temperature != null && l.Pressure != null)
                .OrderByDescending(l => l.CreatedAt)
                .FirstOrDefaultAsync();

            if (latest == null)
            {
                return Json(new { error = "No production data with process parameters found." });
            }

            var request = new QualityPredictionRequest
            {
                Temperature = latest.Temperature!.Value,
                Pressure = latest.Pressure!.Value,
                MixingTime = latest.MixingTime ?? 30.0,
                BatchSize = latest.BatchSize ?? 500.0,
                RawMaterialQualityIndex = latest.RawMaterialQualityIndex ?? 80.0
            };

            var result = await _aiServiceClient.PredictQualityAsync(request);

            if (result == null)
            {
                return Json(new { error = "AI Service is currently unavailable or returned an error." });
            }

            return Json(result);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAnomalyPrediction()
        {
            var latest = await _context.ProductionLogs
                .Where(l => l.Temperature != null && l.Pressure != null)
                .OrderByDescending(l => l.CreatedAt)
                .FirstOrDefaultAsync();

            if (latest == null)
                return Json(new { error = "No production data with process parameters found." });

            double defectRate = latest.ProducedUnits > 0
                ? ((double)latest.DefectiveUnits / latest.ProducedUnits) * 100
                : 0;

            var request = new AnomalyPredictionRequest
            {
                Temperature = latest.Temperature!.Value,
                Pressure = latest.Pressure!.Value,
                MixingTime = latest.MixingTime ?? 30.0,
                BatchSize = latest.BatchSize ?? 500.0,
                DefectRate = Math.Round(defectRate, 2)
            };

            var result = await _aiServiceClient.PredictAnomalyAsync(request);

            if (result == null)
                return Json(new { error = "AI Service is currently unavailable." });

            return Json(result);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
