using AC.MediTrust.Models;
using AC.MediTrust.Models.Entities;
using AC.MediTrust.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace AC.MediTrust.Controllers
{
    [DisplayName("MediTrust")]
    public class HomeController : Controller
    {
        private readonly MediTrustDbContext _context;

        public HomeController(MediTrustDbContext context)
        {
            _context = context;
        }

        [DisplayName("Anasayfa")]
        public async Task<IActionResult> Index()
        {
            HomePageVM vm = new HomePageVM();

            vm.Departments = await _context.Departments.AsNoTracking().ToListAsync();
            vm.Services = await _context.Services.AsNoTracking().ToListAsync();
            vm.Doctors = await _context.Doctors.AsNoTracking().ToListAsync();
            vm.Certifications = await _context.Certifications.AsNoTracking().ToListAsync();

            vm.Page = await _context
                .HomePages
                .AsNoTracking()
                .Include(x => x.CAItems)
                .Include(x => x.EmergencyItems)
                .Include(x => x.EmergencyQAItems)
                .FirstOrDefaultAsync();


            return View(vm);
        }
        [DisplayName("Hakkımızda")]
        [Description("Hello World!")]
        public async Task<IActionResult> About()
        {
            var model = await _context.AboutPages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            ViewBag.Cert = await _context.Certifications.AsNoTracking().ToListAsync();


            return View(model);
        }

        [DisplayName("Departmanlar")]
        public async Task<IActionResult> Departments()
        {
            return View(await _context.Departments
                .AsNoTracking()
                .ToListAsync()
                );
        }

        [DisplayName("Departman Detayı")]
        [HttpGet("~/departman-detay/{id:guid}", Name = "department-detail")]
        public async Task<IActionResult> Departmentsdetail(Guid id)
        {
            return View(await _context
                .Departments
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.DepartmentDetail)
                .FirstOrDefaultAsync()
                );
        }

        [DisplayName("Hizmetler")]
        public async Task<IActionResult> Services()
        {
            ServiceVM vm = new ServiceVM();

            vm.Page = await _context
                .ServicePages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            vm.Categories = await _context
                .ServiceCategories
                .AsNoTracking()
                .Include(x => x.Services)
                .ToListAsync();

            return View(vm);
        }

        [DisplayName("Hizmet Detayı")]
        public async Task<IActionResult> Servicesdetail(Guid id)
        {
            var model = await _context
                .Services
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(x => x.ServiceDetail)
                .Include(x => x.Cards)
                .FirstOrDefaultAsync();

            if (model is null)
                return RedirectToAction(nameof(Services));

            return View(model);
        }
        [DisplayName("Doktorlar")]
        public async Task<IActionResult> Doctors()
        {
            return View(await _context
                .Doctors
                .AsNoTracking()
                .ToListAsync());
        }


        [DisplayName("Randevu")]
        public async Task<IActionResult> Appointment()
        {
            ViewBag.Doctors = new SelectList(await _context.Doctors.AsNoTracking().ToListAsync(),
                "Id",
                "FullName");

            ViewBag.Dep = new SelectList(await _context.Departments
                .AsNoTracking()
                .ToListAsync(),
                "Id",
                "Title");

            return View(await _context
                .Appointments
                .AsNoTracking()
                .Include(x => x.ProcessItems)
                .FirstOrDefaultAsync());
        }


        [DisplayName("Müşteri Yorumları")]
        public async Task<IActionResult> Testimonials()
        {
            TestimonialVM vm = new TestimonialVM();

            vm.FirstSection = await _context
                .Testimonials
                .AsNoTracking()
                .Take(2)
                .ToListAsync();

            vm.SecondSection = await _context
                .Testimonials
                .AsNoTracking()
                .Skip(2)
                .ToListAsync();

            return View(vm);
        }


        [DisplayName("Sık Sorulan Sorular")]
        public async Task<IActionResult> FaQ()
        {
            FaqVM vm = new FaqVM();

            vm.Page = await _context
                .FaqPages
                .AsNoTracking()
                .FirstOrDefaultAsync();

            vm.Faqs = await _context
                .Faqs
                .AsNoTracking()
                .ToListAsync();

            return View(vm);
        }
        [DisplayName("Galeri")]
        public async Task<IActionResult> Gallery()
        {
            var model = await _context
                .ImageCategories
                .AsNoTracking()
                .Include(x => x.GalleryImages)
                .ToListAsync();

            return View(model);
        }
        [DisplayName("Şartlar ve Koşular")]
        public IActionResult Terms()
        {
            return View();
        }
        [DisplayName("Gizlilik Politikası")]
        public IActionResult Privacy()
        {
            return View();
        }
        [DisplayName("Sayfa Bulunamadı")]
        public IActionResult NotFoundPage()
        {
            return View();
        }

        [DisplayName("İletişim")]
        public async Task<IActionResult> Contact()
        {
            return View(await _context.ContactPages.AsNoTracking().FirstOrDefaultAsync());
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string name, string email, string subject, string message)
        {
            await _context.ContactMessages
                .AddAsync(new ContactMessage
                {
                    Id = Guid.NewGuid(),
                    EmailAddress = email,
                    FullName = name,
                    IsReaded = false,
                    Message = message,
                    Subject = subject,
                    SendDate = DateTime.Now,
                });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Contact));
        }

        [HttpPost]
        public async Task<IActionResult> SendAppointment(string name, string email, string phone, Guid department, DateTime date, Guid doctor, string message)
        {
            await _context.AppointmenMessages
                .AddAsync(new AppointmenMessage
                {
                    Id = Guid.NewGuid(),
                    BookingDate = date,
                    CreatedAt = DateTime.Now,
                    DepartmentId = department,
                    DoctorId = doctor,
                    EmailAddress = email,
                    IsActive = true,
                    Message = message,
                    PhoneNumber = phone,
                });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Appointment));
        }

    }
}
