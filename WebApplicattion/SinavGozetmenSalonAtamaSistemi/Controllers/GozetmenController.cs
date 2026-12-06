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
    public class GozetmenController : Controller
    {
        private readonly SinavDbContext _context;

        public GozetmenController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: Gozetmen
        public async Task<IActionResult> Index()
        {
            return View(await _context.Gozetmenler.ToListAsync());
        }

        // GET: Gozetmen/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gozetmen = await _context.Gozetmenler
                .FirstOrDefaultAsync(m => m.GozetmenID == id);
            if (gozetmen == null)
            {
                return NotFound();
            }

            return View(gozetmen);
        }

        // GET: Gozetmen/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gozetmen/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GozetmenID,KullaniciID,PersonelNo,Ad,Soyad,Unvan,Bolum")] Gozetmen gozetmen)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gozetmen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gozetmen);
        }

        // GET: Gozetmen/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gozetmen = await _context.Gozetmenler.FindAsync(id);
            if (gozetmen == null)
            {
                return NotFound();
            }
            return View(gozetmen);
        }

        // POST: Gozetmen/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("GozetmenID,KullaniciID,PersonelNo,Ad,Soyad,Unvan,Bolum")] Gozetmen gozetmen)
        {
            if (id != gozetmen.GozetmenID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gozetmen);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GozetmenExists(gozetmen.GozetmenID))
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
            return View(gozetmen);
        }

        // GET: Gozetmen/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gozetmen = await _context.Gozetmenler
                .FirstOrDefaultAsync(m => m.GozetmenID == id);
            if (gozetmen == null)
            {
                return NotFound();
            }

            return View(gozetmen);
        }

        // POST: Gozetmen/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gozetmen = await _context.Gozetmenler.FindAsync(id);
            if (gozetmen != null)
            {
                _context.Gozetmenler.Remove(gozetmen);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GozetmenExists(int id)
        {
            return _context.Gozetmenler.Any(e => e.GozetmenID == id);
        }
    }
}
