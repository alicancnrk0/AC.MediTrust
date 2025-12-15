using AC.MediTrust.Models;
using AC.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AC.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly MediTrustDbContext _context;

        public AppointmentsController(MediTrustDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _context
                .Appointments.FirstOrDefaultAsync();

            if (model == null)
            {
                await _context
                    .Appointments
                    .AddAsync(new Appointment
                    {
                        Id = Guid.NewGuid(),
                    });
                await _context.SaveChangesAsync();
                model = await _context.Appointments.FirstOrDefaultAsync();
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var model = await _context.Appointments.FirstOrDefaultAsync();

            if (model == null) return RedirectToAction(nameof(Index));

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Appointment model)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

    }
}
