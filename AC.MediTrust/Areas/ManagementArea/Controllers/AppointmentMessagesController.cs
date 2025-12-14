using AC.MediTrust.Models;
using AC.MediTrust.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AC.MediTrust.Areas.ManagementArea.Controllers
{
    [Area("ManagementArea")]
    public class AppointmentMessagesController : Controller
    {
        private readonly MediTrustDbContext _context;

        public AppointmentMessagesController(MediTrustDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            

            return View(await _context.AppointmenMessages.ToListAsync());
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _context.AppointmenMessages.FindAsync(id);
            
            if (model == null)
                return RedirectToAction(nameof(Index));

            ViewBag.Doctor = _context.Doctors.Find(model.DoctorId)?.FullName;

            ViewBag.Message = _context.Departments.Find(model.DepartmentId)?.Title;

            return View(model);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await _context.AppointmenMessages.FindAsync(id);
            if (model == null)
                return Json(new
                {
                    message = "Veri bulunamadı!",
                    status = false,
                });

            model.IsActive = false;
            _context.AppointmenMessages.Update(model);
            _context.SaveChanges();

            return Json(new { message = "Veri Silindi!", status = true });
        }
    
    }
}
