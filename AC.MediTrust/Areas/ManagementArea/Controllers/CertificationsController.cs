using AC.MediTrust.Models;
using AC.MediTrust.Models.Entities;
using AC.MediTrust.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AC.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class CertificationsController : Controller
    {
        private readonly MediTrustDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CertificationsController(MediTrustDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Certifications.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Certification model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);

                model.Id = Guid.NewGuid();
                await _context.Certifications.AddAsync(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await _context.Certifications.FindAsync(id);

            if (model == null)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Certification model, IFormFile? Img)
        {
            if (ModelState.IsValid)
            {
                if (Img != null)
                {
                    if (!string.IsNullOrWhiteSpace(model.ImageUrl))
                        await FileUploader.DeleteAsync(_env, model.ImageUrl);
                    model.ImageUrl = await FileUploader.UploadAsync(_env, Img);
                }

                _context.Certifications.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.Certifications.FindAsync(id);
            if (model == null)
                return Json(new { message = "Veri Bulunamadı", status = false });

            _context.Certifications.Remove(model);
            await _context.SaveChangesAsync();
            return Json(new { message = "Veri Silindi", status = true });

        }

    }
}
