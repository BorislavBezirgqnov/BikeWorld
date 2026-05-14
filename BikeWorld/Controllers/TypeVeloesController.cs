using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BikeWorld.Data;
using BikeWorld.Models;

namespace BikeWorld.Controllers
{
    public class TypeVeloesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TypeVeloesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TypeVeloes
        public async Task<IActionResult> Index()
        {
            return View(await _context.TypeVelos.ToListAsync());
        }

        // GET: TypeVeloes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var typeVelo = await _context.TypeVelos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (typeVelo == null)
            {
                return NotFound();
            }

            return View(typeVelo);
        }

        // GET: TypeVeloes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TypeVeloes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] TypeVelo typeVelo)
        {
            typeVelo.DateRegOn = DateTime.Now;
            if (ModelState.IsValid)
            {
                _context.Add(typeVelo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(typeVelo);
        }

        // GET: TypeVeloes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var typeVelo = await _context.TypeVelos.FindAsync(id);
            if (typeVelo == null)
            {
                return NotFound();
            }
            return View(typeVelo);
        }

        // POST: TypeVeloes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Description")] TypeVelo typeVelo)
        {
            typeVelo.DateRegOn = DateTime.Now;
            if (id != typeVelo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(typeVelo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TypeVeloExists(typeVelo.Id))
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
            return View(typeVelo);
        }

        // GET: TypeVeloes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var typeVelo = await _context.TypeVelos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (typeVelo == null)
            {
                return NotFound();
            }

            return View(typeVelo);
        }

        // POST: TypeVeloes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var typeVelo = await _context.TypeVelos.FindAsync(id);
            if (typeVelo != null)
            {
                _context.TypeVelos.Remove(typeVelo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TypeVeloExists(int id)
        {
            return _context.TypeVelos.Any(e => e.Id == id);
        }
    }
}
