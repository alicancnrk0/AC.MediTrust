using AC.MediTrust.Models;
using AC.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AC.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class FaqsPagesController : Controller
    {
        private readonly MediTrustDbContext _context;

        public FaqsPagesController(MediTrustDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _context.FaqPages.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context.FaqPages.AddAsync(new FaqPage
                {
                    Id = Guid.NewGuid(),
                });
                await _context.SaveChangesAsync();
                model = await _context.FaqPages.FirstOrDefaultAsync();
            }

            return View(model);
        }

        public async Task<IActionResult> Edit()
        {
            return View(await _context.FaqPages.FirstOrDefaultAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FaqPage model)
        {
            if (ModelState.IsValid)
            {
                _context.FaqPages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

    }
}
