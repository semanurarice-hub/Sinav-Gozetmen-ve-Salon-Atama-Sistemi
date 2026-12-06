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
    public class AkademikDonemsController : Controller
    {
        private readonly SinavDbContext _context;

        public AkademikDonemsController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: AkademikDonems
        public async Task<IActionResult> Index()
        {
            return View(await _context.AkademikDonemler.ToListAsync());
        }

        // GET: AkademikDonems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var akademikDonem = await _context.AkademikDonemler
                .FirstOrDefaultAsync(m => m.DonemID == id);
            if (akademikDonem == null)
            {
                return NotFound();
            }

            return View(akademikDonem);
        }

        // GET: AkademikDonems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AkademikDonems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DonemID,AkademikYil,DonemAdi")] AkademikDonem akademikDonem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(akademikDonem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(akademikDonem);
        }

        // GET: AkademikDonems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var akademikDonem = await _context.AkademikDonemler.FindAsync(id);
            if (akademikDonem == null)
            {
                return NotFound();
            }
            return View(akademikDonem);
        }

        // POST: AkademikDonems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DonemID,AkademikYil,DonemAdi")] AkademikDonem akademikDonem)
        {
            if (id != akademikDonem.DonemID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(akademikDonem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AkademikDonemExists(akademikDonem.DonemID))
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
            return View(akademikDonem);
        }

        // GET: AkademikDonems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var akademikDonem = await _context.AkademikDonemler
                .FirstOrDefaultAsync(m => m.DonemID == id);
            if (akademikDonem == null)
            {
                return NotFound();
            }

            return View(akademikDonem);
        }

        // POST: AkademikDonems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var akademikDonem = await _context.AkademikDonemler.FindAsync(id);
            if (akademikDonem != null)
            {
                _context.AkademikDonemler.Remove(akademikDonem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AkademikDonemExists(int id)
        {
            return _context.AkademikDonemler.Any(e => e.DonemID == id);
        }
    }
}
