using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SinavGozetmenSalonAtamaSistemi.Data;
using SinavGozetmenSalonAtamaSistemi.Models;

namespace SinavGozetmenSalonAtamaSistemi.Controllers
{
    public class SinavSalonsController : Controller
    {
        private readonly SinavDbContext _context;

        public SinavSalonsController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: SinavSalons
        public async Task<IActionResult> Index()
        {
            return View(await _context.SinavSalonlari.ToListAsync());
        }

        // GET: SinavSalons/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinavSalon = await _context.SinavSalonlari
                .FirstOrDefaultAsync(m => m.SinavSalonID == id);
            if (sinavSalon == null)
            {
                return NotFound();
            }

            return View(sinavSalon);
        }

        // GET: SinavSalons/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SinavSalons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SinavSalonID,SinavID,SalonID")] SinavSalon sinavSalon)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sinavSalon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sinavSalon);
        }

        // GET: SinavSalons/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinavSalon = await _context.SinavSalonlari.FindAsync(id);
            if (sinavSalon == null)
            {
                return NotFound();
            }
            return View(sinavSalon);
        }

        // POST: SinavSalons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SinavSalonID,SinavID,SalonID")] SinavSalon sinavSalon)
        {
            if (id != sinavSalon.SinavSalonID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sinavSalon);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SinavSalonExists(sinavSalon.SinavSalonID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(sinavSalon);
        }

        // GET: SinavSalons/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinavSalon = await _context.SinavSalonlari
                .FirstOrDefaultAsync(m => m.SinavSalonID == id);
            if (sinavSalon == null)
            {
                return NotFound();
            }

            return View(sinavSalon);
        }

        // POST: SinavSalons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sinavSalon = await _context.SinavSalonlari.FindAsync(id);
            if (sinavSalon != null)
            {
                _context.SinavSalonlari.Remove(sinavSalon);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SinavSalonExists(int id)
        {
            return _context.SinavSalonlari.Any(e => e.SinavSalonID == id);
        }
    }
}
