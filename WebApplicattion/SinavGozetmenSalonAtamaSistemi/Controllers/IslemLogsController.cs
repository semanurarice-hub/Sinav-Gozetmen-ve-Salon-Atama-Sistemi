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
    public class IslemLogsController : Controller
    {
        private readonly SinavDbContext _context;

        public IslemLogsController(SinavDbContext context)
        {
            _context = context;
        }

        // GET: IslemLogs
        public async Task<IActionResult> Index()
        {
            return View(await _context.IslemLoglari.ToListAsync());
        }

        // GET: IslemLogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var islemLog = await _context.IslemLoglari
                .FirstOrDefaultAsync(m => m.LogID == id);
            if (islemLog == null)
            {
                return NotFound();
            }

            return View(islemLog);
        }

        // GET: IslemLogs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: IslemLogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LogID,KullaniciID,IslemTuru,Aciklama,Tarih")] IslemLog islemLog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(islemLog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(islemLog);
        }

        // GET: IslemLogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var islemLog = await _context.IslemLoglari.FindAsync(id);
            if (islemLog == null)
            {
                return NotFound();
            }
            return View(islemLog);
        }

        // POST: IslemLogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LogID,KullaniciID,IslemTuru,Aciklama,Tarih")] IslemLog islemLog)
        {
            if (id != islemLog.LogID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(islemLog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IslemLogExists(islemLog.LogID))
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
            return View(islemLog);
        }

        // GET: IslemLogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var islemLog = await _context.IslemLoglari
                .FirstOrDefaultAsync(m => m.LogID == id);
            if (islemLog == null)
            {
                return NotFound();
            }

            return View(islemLog);
        }

        // POST: IslemLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var islemLog = await _context.IslemLoglari.FindAsync(id);
            if (islemLog != null)
            {
                _context.IslemLoglari.Remove(islemLog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IslemLogExists(int id)
        {
            return _context.IslemLoglari.Any(e => e.LogID == id);
        }
    }
}
