using AC.MediTrust.Models;
using AC.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AC.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class DoctorsController : Controller
    {
        private readonly MediTrustDbContext _context;

        public DoctorsController(MediTrustDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Doctors.AsNoTracking().ToListAsync());
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid();
                await _context.Doctors.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.Doctors.FindAsync(id);

            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doctor model)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);

        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.Doctors.FindAsync(id);

            if (model == null)
                return Json(new { message = "Veri Bulunamadı", status = false });
            _context.Doctors.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri Silindi", status = true });
        }

    }
}
