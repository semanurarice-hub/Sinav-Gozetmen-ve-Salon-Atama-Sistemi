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
    public class GozetmenIzinsController : Controller
    {
        private readonly SinavDbContext _context;

        public GozetmenIzinsController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: GozetmenIzins
        public async Task<IActionResult> Index()
        {
            return View(await _context.GozetmenIzinleri.ToListAsync());
        }

        // GET: GozetmenIzins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gozetmenIzin = await _context.GozetmenIzinleri
                .FirstOrDefaultAsync(m => m.IzinID == id);
            if (gozetmenIzin == null)
            {
                return NotFound();
            }

            return View(gozetmenIzin);
        }

        // GET: GozetmenIzins/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: GozetmenIzins/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IzinID,GozetmenID,IzinTarihi")] GozetmenIzin gozetmenIzin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gozetmenIzin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gozetmenIzin);
        }

        // GET: GozetmenIzins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gozetmenIzin = await _context.GozetmenIzinleri.FindAsync(id);
            if (gozetmenIzin == null)
            {
                return NotFound();
            }
            return View(gozetmenIzin);
        }

        // POST: GozetmenIzins/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IzinID,GozetmenID,IzinTarihi")] GozetmenIzin gozetmenIzin)
        {
            if (id != gozetmenIzin.IzinID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gozetmenIzin);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GozetmenIzinExists(gozetmenIzin.IzinID))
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
            return View(gozetmenIzin);
        }

        // GET: GozetmenIzins/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gozetmenIzin = await _context.GozetmenIzinleri
                .FirstOrDefaultAsync(m => m.IzinID == id);
            if (gozetmenIzin == null)
            {
                return NotFound();
            }

            return View(gozetmenIzin);
        }

        // POST: GozetmenIzins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gozetmenIzin = await _context.GozetmenIzinleri.FindAsync(id);
            if (gozetmenIzin != null)
            {
                _context.GozetmenIzinleri.Remove(gozetmenIzin);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GozetmenIzinExists(int id)
        {
            return _context.GozetmenIzinleri.Any(e => e.IzinID == id);
        }
    }
}
