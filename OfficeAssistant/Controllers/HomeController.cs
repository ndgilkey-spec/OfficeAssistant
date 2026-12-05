using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeAssistant.Models;
using System.Diagnostics;

namespace OfficeAssistant.Controllers
{
    public class HomeController : Controller
    {
        private readonly OfficeContext context;


        public HomeController(OfficeContext context)
        {
            this.context = context;
        }

        public IActionResult Index(DateTime? date)
        {
            //setsup a default date
            DateTime day = (date ?? DateTime.Today).Date;
            DateTime nextDay = day.AddDays(1);

            //Gets all appointments
            var appointments = context.Appointments
                .Include(a => a.ClientId)
                .Include(a => a.StaffId)
                .Where(a => a.StartTime >= day && a.StartTime < nextDay)
                .OrderBy(a => a.StartTime)
                .ToList();

            ViewBag.Availability = context.StaffAvailability
                .Include(a => a.StaffId)
                .Where(a => a.StartTime >= day && a.StartTime < nextDay)
                .OrderBy(a => a.StartTime)
                .ToList();

            ViewBag.Date = day;
            ViewBag.LastDate = day.AddDays(-1);
            ViewBag.NextDate = day.AddDays(1);

            return View(appointments);
        }
    }
}
