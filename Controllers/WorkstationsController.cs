using FactoryDashboard.Data;
using FactoryDashboard.Models;
using FactoryDashboard.Resources;
using FactoryDashboard.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace FactoryDashboard.Controllers
{
    [Authorize]
    public class WorkstationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public WorkstationsController(AppDbContext context, IStringLocalizer<SharedResource> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        // GET: /Workstations
        public async Task<IActionResult> Index()
        {
            var workstations = await _context.Workstations
                .Include(w => w.Translations)
                .ToListAsync();
            workstations = workstations.OrderBy(w => w.Name).ToList();
            return View(workstations);
        }

        // GET: /Workstations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var workstation = await _context.Workstations
                .Include(w => w.Translations)
                .FirstOrDefaultAsync(w => w.Id == id);

            if(workstation == null) return NotFound();

            return View(workstation);
        }

        // GET: /Workstation/Create
        public IActionResult Create()
        {
            return View(new WorkstationCreateViewModel());
        }

        // POST: /Workstations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkstationCreateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var currentLang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                var workstation = new Workstation
                {
                    Code = vm.Code,
                    HourlyCapacity = vm.HourlyCapacity,
                    Status = vm.Status,
                    CreatedAt = DateTime.Now,
                    Translations = new List<WorkstationTranslation>
                    {
                        new() { LanguageCode = currentLang, Name = vm.Name }
                    }
                };

                _context.Workstations.Add(workstation);
                await _context.SaveChangesAsync();
                TempData["Success"] = _localizer["WorkstationCreated", vm.Name].Value;
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        // GET: /Workstations/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var workstation = await _context.Workstations
                .Include(w => w.Translations)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workstation == null) return NotFound();

            var currentLang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var vm = new WorkstationCreateViewModel
            {
                Id = workstation.Id,
                Code = workstation.Code,
                HourlyCapacity = workstation.HourlyCapacity,
                Status = workstation.Status,
                Name = workstation.Translations
                .FirstOrDefault(t => t.LanguageCode == currentLang)?.Name ?? string.Empty,
                Translations = workstation.Translations
                .Select(t => new TranslationItem
                {
                    LanguageCode = t.LanguageCode,
                    Name = t.Name,
                    IsCurrentLanguage = t.LanguageCode == currentLang
                })
                .ToList()
                };

            return View(vm);
        }

        // POST: /Workstations/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkstationCreateViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var workstation = await _context.Workstations
                    .Include(w => w.Translations)
                    .FirstOrDefaultAsync(w => w.Id == id);

                    if (workstation == null) return NotFound();

                    workstation.Code = vm.Code;
                    workstation.HourlyCapacity = vm.HourlyCapacity;
                    workstation.Status = vm.Status;

                    var currentLang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                    var currentTranslation = workstation.Translations
                            .FirstOrDefault(t => t.LanguageCode == currentLang);

                    if (currentTranslation != null)
                    {
                        currentTranslation.Name = vm.Name;
                    }
                    else
                    {
                        workstation.Translations.Add(new WorkstationTranslation
                        {
                            LanguageCode = currentLang,
                            Name = vm.Name
                        });
                    }

                    if (vm.Translations != null && vm.Translations.Any())
                    {
                        foreach (var transVm in vm.Translations)
                        {
                            if (transVm.LanguageCode == currentLang) continue;

                            var existing = workstation.Translations
                                .FirstOrDefault(t => t.LanguageCode == transVm.LanguageCode);

                            if (existing != null)
                            {
                                existing.Name = transVm.Name;
                            }
                            else if (!string.IsNullOrWhiteSpace(transVm.Name))
                            {
                                workstation.Translations.Add(new WorkstationTranslation
                                {
                                    LanguageCode = transVm.LanguageCode,
                                    Name = transVm.Name
                                });
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = _localizer["WorkstationUpdated", workstation.Name].Value;
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await WorkstationExists(id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        // GET: /Workstations/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var workstation = await _context.Workstations
                .Include(w => w.Translations)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workstation == null) return NotFound();

            return View(workstation);
        }

        // POST: /Workstations/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var workstation = await _context.Workstations.FindAsync(id);
            if (workstation != null)
            {
                _context.Workstations.Remove(workstation);
                await _context.SaveChangesAsync();
                TempData["Success"] = _localizer["WorkstationDeleted", workstation.Name].Value;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> WorkstationExists(int id)
        {
            return await _context.Workstations.AnyAsync(w => w.Id == id);
        }
    }
}
