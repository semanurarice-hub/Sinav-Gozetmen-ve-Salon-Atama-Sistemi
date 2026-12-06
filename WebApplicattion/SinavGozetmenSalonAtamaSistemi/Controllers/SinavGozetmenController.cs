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
    public class SinavGozetmenController : Controller
    {
        private readonly SinavDbContext _context;

        public SinavGozetmenController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: SinavGozetmen
        public async Task<IActionResult> Index()
        {
            return View(await _context.SinavGozetmenleri.ToListAsync());
        }

        // GET: SinavGozetmen/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinavGozetmen = await _context.SinavGozetmenleri
                .FirstOrDefaultAsync(m => m.SinavGozetmenID == id);
            if (sinavGozetmen == null)
            {
                return NotFound();
            }

            return View(sinavGozetmen);
        }

        // GET: SinavGozetmen/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SinavGozetmen/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SinavGozetmenID,SinavID,GozetmenID")] SinavGozetmen sinavGozetmen)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sinavGozetmen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sinavGozetmen);
        }

        // GET: SinavGozetmen/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinavGozetmen = await _context.SinavGozetmenleri.FindAsync(id);
            if (sinavGozetmen == null)
            {
                return NotFound();
            }
            return View(sinavGozetmen);
        }

        // POST: SinavGozetmen/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SinavGozetmenID,SinavID,GozetmenID")] SinavGozetmen sinavGozetmen)
        {
            if (id != sinavGozetmen.SinavGozetmenID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sinavGozetmen);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SinavGozetmenExists(sinavGozetmen.SinavGozetmenID))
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
            return View(sinavGozetmen);
        }

        // GET: SinavGozetmen/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinavGozetmen = await _context.SinavGozetmenleri
                .FirstOrDefaultAsync(m => m.SinavGozetmenID == id);
            if (sinavGozetmen == null)
            {
                return NotFound();
            }

            return View(sinavGozetmen);
        }

        // POST: SinavGozetmen/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sinavGozetmen = await _context.SinavGozetmenleri.FindAsync(id);
            if (sinavGozetmen != null)
            {
                _context.SinavGozetmenleri.Remove(sinavGozetmen);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SinavGozetmenExists(int id)
        {
            return _context.SinavGozetmenleri.Any(e => e.SinavGozetmenID == id);
        }
    }
}
