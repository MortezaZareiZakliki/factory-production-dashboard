using FactoryDashboard.Data;
using FactoryDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FactoryDashboard.Controllers
{
    [Authorize]
    public class WorkstationsController : Controller
    {
        private readonly AppDbContext _context;

        public WorkstationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Workstations
        public async Task<IActionResult> Index()
        {
            var workstations = await _context.Workstations.OrderBy(w => w.Name).ToListAsync();
            return View(workstations);
        }

        // GET: /Workstations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var workstation = await _context.Workstations.FirstOrDefaultAsync(w => w.Id == id);

            if(workstation == null) return NotFound();

            return View(workstation);
        }

        // GET: /Workstation/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Workstations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Workstation workstation)
        {
            if (ModelState.IsValid)
            {
                workstation.CreatedAt = DateTime.Now; // server-side (not in HasData)
                _context.Add(workstation);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Workstation '{workstation.Name}' created successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(workstation);
        }

        // GET: /Workstations/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var workstation = await _context.Workstations.FindAsync(id);
            if (workstation == null) return NotFound();

            return View(workstation);
        }

        // POST: /Workstations/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Workstation workstation)
        {
            if (id != workstation.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(workstation);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Workstation '{workstation.Name}' updated succesfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await WorkstationExists(id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(workstation);
        }

        // GET: /Workstations/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var workstation = await _context.Workstations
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
                TempData["Success"] = $"Workstation '{workstation.Name}' deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> WorkstationExists(int id)
        {
            return await _context.Workstations.AnyAsync(w => w.Id == id);
        }
    }
}
