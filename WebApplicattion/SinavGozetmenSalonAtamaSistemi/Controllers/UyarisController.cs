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
    public class UyarisController : Controller
    {
        private readonly SinavDbContext _context;

        public UyarisController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: Uyaris
        public async Task<IActionResult> Index()
        {
            return View(await _context.Uyarilar.ToListAsync());
        }

        // GET: Uyaris/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uyari = await _context.Uyarilar
                .FirstOrDefaultAsync(m => m.UyariID == id);
            if (uyari == null)
            {
                return NotFound();
            }

            return View(uyari);
        }

        // GET: Uyaris/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Uyaris/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UyariID,UyariMesaji,Tarih,OkunduMu")] Uyari uyari)
        {
            if (ModelState.IsValid)
            {
                _context.Add(uyari);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(uyari);
        }

        // GET: Uyaris/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uyari = await _context.Uyarilar.FindAsync(id);
            if (uyari == null)
            {
                return NotFound();
            }
            return View(uyari);
        }

        // POST: Uyaris/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UyariID,UyariMesaji,Tarih,OkunduMu")] Uyari uyari)
        {
            if (id != uyari.UyariID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(uyari);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UyariExists(uyari.UyariID))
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
            return View(uyari);
        }

        // GET: Uyaris/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uyari = await _context.Uyarilar
                .FirstOrDefaultAsync(m => m.UyariID == id);
            if (uyari == null)
            {
                return NotFound();
            }

            return View(uyari);
        }

        // POST: Uyaris/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var uyari = await _context.Uyarilar.FindAsync(id);
            if (uyari != null)
            {
                _context.Uyarilar.Remove(uyari);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UyariExists(int id)
        {
            return _context.Uyarilar.Any(e => e.UyariID == id);
        }
    }
}
