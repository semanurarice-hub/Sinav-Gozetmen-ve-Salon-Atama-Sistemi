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
    public class SinavsController : Controller
    {
        private readonly SinavDbContext _context;

        public SinavsController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: Sinavs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Sinavlar.ToListAsync());
        }

        // GET: Sinavs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinav = await _context.Sinavlar
                .FirstOrDefaultAsync(m => m.SinavID == id);
            if (sinav == null)
            {
                return NotFound();
            }

            return View(sinav);
        }

        // GET: Sinavs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Sinavs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SinavID,DonemID,DersID,SinavTuru,Tarih,BaslangicSaati,SureDakika,OgrenciSayisi,Durum")] Sinav sinav)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sinav);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sinav);
        }

        // GET: Sinavs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinav = await _context.Sinavlar.FindAsync(id);
            if (sinav == null)
            {
                return NotFound();
            }
            return View(sinav);
        }

        // POST: Sinavs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SinavID,DonemID,DersID,SinavTuru,Tarih,BaslangicSaati,SureDakika,OgrenciSayisi,Durum")] Sinav sinav)
        {
            if (id != sinav.SinavID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sinav);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SinavExists(sinav.SinavID))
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
            return View(sinav);
        }

        // GET: Sinavs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sinav = await _context.Sinavlar
                .FirstOrDefaultAsync(m => m.SinavID == id);
            if (sinav == null)
            {
                return NotFound();
            }

            return View(sinav);
        }

        // POST: Sinavs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sinav = await _context.Sinavlar.FindAsync(id);
            if (sinav != null)
            {
                _context.Sinavlar.Remove(sinav);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SinavExists(int id)
        {
            return _context.Sinavlar.Any(e => e.SinavID == id);
        }
    }
}
