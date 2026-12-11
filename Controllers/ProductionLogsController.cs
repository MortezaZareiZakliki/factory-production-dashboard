using FactoryDashboard.Data;
using FactoryDashboard.Models;
using FactoryDashboard.Resources;
using FactoryDashboard.Services;
using FactoryDashboard.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.Json;

namespace FactoryDashboard.Controllers;

[Authorize]
public class ProductionLogsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly IAiServiceClient _aiServiceClient;

    public ProductionLogsController(AppDbContext context, IStringLocalizer<SharedResource> localizer, IAiServiceClient aiServiceClient)
    {
        _context = context;
        _localizer = localizer;
        _aiServiceClient = aiServiceClient;
    }

    // GET: /ProductionLogs?workstationId=1&fromDate=...&toDate=...
    public async Task<IActionResult> Index(int? workstationId, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.ProductionLogs
            .Include(p => p.Workstation)
            .ThenInclude(w => w!.Translations)
            .AsQueryable();

        if (workstationId.HasValue)
            query = query.Where(p => p.WorkstationId == workstationId.Value);

        if (fromDate.HasValue)
            query = query.Where(p => p.LogDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(p => p.LogDate <= toDate.Value);

        var logs = await query
            .OrderByDescending(p => p.LogDate)
            .ThenBy(p => p.Shift)
            .ToListAsync();

        var workstations = await _context.Workstations.ToListAsync();

        var vm = new ProductionLogListViewModel
        {
            Logs = logs,
            Workstations = workstations.OrderBy(w => w.Name).ToList(),
            FilterWorkstationId = workstationId,
            FilterFromDate = fromDate,
            FilterToDate = toDate,
            TotalProduced = logs.Sum(l => l.ProducedUnits),
            TotalDefective = logs.Sum(l => l.DefectiveUnits)
        };

        return View(vm);
    }

    // GET: /ProductionLogs/Create
    public async Task<IActionResult> Create()
    {
        var workstationsFromDb = await _context.Workstations
        .Include(w => w.Translations)
        .Where(w => w.Status == WorkstationStatus.Active)
        .ToListAsync();

        var selectListItems = workstationsFromDb
        .OrderBy(w => w.Name)
        .Select(w => new SelectListItem
        {
            Value = w.Id.ToString(),
            Text = $"{w.Name} ({w.Code})"
        })
        .ToList();

        var vm = new ProductionLogCreateViewModel
        {
            Workstations = selectListItems
        };
        return View(vm);
    }

    // POST: /ProductionLogs/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductionLogCreateViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var log = new ProductionLog
            {
                WorkstationId = vm.WorkstationId,
                LogDate = vm.LogDate,
                Shift = vm.Shift,
                ProducedUnits = vm.ProducedUnits,
                DefectiveUnits = vm.DefectiveUnits,
                Notes = vm.Notes,
                CreatedAt = DateTime.Now,

                Temperature = vm.Temperature,
                Pressure = vm.Pressure,
                MixingTime = vm.MixingTime,
                BatchSize = vm.BatchSize,
                RawMaterialQualityIndex = vm.RawMaterialQualityIndex
            };

            _context.ProductionLogs.Add(log);
            await _context.SaveChangesAsync();
            TempData["Success"] = _localizer["ProductionLogCreated"].Value;
            return RedirectToAction(nameof(Index));
        }

        vm.Workstations = await GetWorkstationsForDropdown();

        return View(vm);
    }

    // GET: /ProductionLogs/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var log = await _context.ProductionLogs
            .Include(p => p.Workstation)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (log == null) return NotFound();
        return View(log);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var log = await _context.ProductionLogs
            .Include(p => p.Workstation)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (log == null) return NotFound();

        var vm = new ProductionLogCreateViewModel
        {
            Id = log.Id,
            WorkstationId = log.WorkstationId,
            LogDate = log.LogDate,
            Shift = log.Shift,
            ProducedUnits = log.ProducedUnits,
            DefectiveUnits = log.DefectiveUnits,
            Notes = log.Notes,

            Temperature = log.Temperature,
            Pressure = log.Pressure,
            MixingTime = log.MixingTime,
            BatchSize = log.BatchSize,
            RawMaterialQualityIndex = log.RawMaterialQualityIndex,

            Workstations = await GetWorkstationsForDropdown()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductionLogCreateViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var log = await _context.ProductionLogs.FindAsync(id);
            if (log == null) return NotFound();

            log.WorkstationId = vm.WorkstationId;
            log.LogDate = vm.LogDate;
            log.Shift = vm.Shift;
            log.ProducedUnits = vm.ProducedUnits;
            log.DefectiveUnits = vm.DefectiveUnits;
            log.Notes = vm.Notes;

            log.Temperature = vm.Temperature;
            log.Pressure = vm.Pressure;
            log.MixingTime = vm.MixingTime;
            log.BatchSize = vm.BatchSize;
            log.RawMaterialQualityIndex = vm.RawMaterialQualityIndex;

            await _context.SaveChangesAsync();
            TempData["Success"] = _localizer["ProductionLogUpdated"].Value;
            return RedirectToAction(nameof(Index));
        }

        vm.Workstations = await GetWorkstationsForDropdown();
        return View(vm);
    }

    // POST: /ProductionLogs/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var log = await _context.ProductionLogs.FindAsync(id);
        if (log != null)
        {
            _context.ProductionLogs.Remove(log);
            await _context.SaveChangesAsync();
            TempData["Success"] = _localizer["ProductionLogDeleted"].Value;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var log = await _context.ProductionLogs
            .Include(p => p.Workstation)
            .ThenInclude(w => w.Translations)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (log == null) return NotFound();

        return View(log);
    }

    private async Task<List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> GetWorkstationsForDropdown()
    {
        var workstations = await _context.Workstations
            .Include(w => w.Translations) // حتماً برای ترجمه
            .Where(w => w.Status == WorkstationStatus.Active)
            .ToListAsync();

        return workstations
            .OrderBy(w => w.Name)
            .Select(w => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Name} ({w.Code})"
            })
            .ToList();
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> PreviewAiPrediction([FromBody] ProductionLogCreateViewModel vm)
    {
        double defectRate = vm.ProducedUnits > 0
            ? ((double)vm.DefectiveUnits / vm.ProducedUnits) * 100
            : 0;

        var qualityRequest = new QualityPredictionRequest
        {
            Temperature = vm.Temperature ?? 85.0,
            Pressure = vm.Pressure ?? 1.4,
            MixingTime = vm.MixingTime ?? 30.0,
            BatchSize = vm.BatchSize ?? 500.0,
            RawMaterialQualityIndex = vm.RawMaterialQualityIndex ?? 80.0
        };

        var anomalyRequest = new AnomalyPredictionRequest
        {
            Temperature = vm.Temperature ?? 85.0,
            Pressure = vm.Pressure ?? 1.4,
            MixingTime = vm.MixingTime ?? 30.0,
            BatchSize = vm.BatchSize ?? 500.0,
            DefectRate = Math.Round(defectRate, 2)
        };

        var qualityTask = _aiServiceClient.PredictQualityAsync(qualityRequest);
        var anomalyTask = _aiServiceClient.PredictAnomalyAsync(anomalyRequest);

        await Task.WhenAll(qualityTask, anomalyTask);

        var qualityResult = await qualityTask;
        var anomalyResult = await anomalyTask;

        if (qualityResult == null || anomalyResult == null)
        {
            return Json(new { error = "AI Service is unavailable. You can still save the log manually." });
        }

        return Json(new
        {
            quality = new
            {
                predictedDefectRate = qualityResult.PredictedDefectRate,
                status = qualityResult.Status
            },
            anomaly = new
            {
                isAnomaly = anomalyResult.IsAnomaly,
                severity = anomalyResult.Severity,
                score = anomalyResult.AnomalyScore
            }
        });
    }
}