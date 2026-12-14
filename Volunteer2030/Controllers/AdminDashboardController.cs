using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volunteer2030.Data;

namespace Volunteer2030.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AdminDashboard
        public async Task<IActionResult> Index()
        {
            // Calculate statistics
            var stats = new
            {
                TotalOpportunities = await _context.Opportunities.CountAsync(),
                TotalApplications = await _context.VolunteerApplications.CountAsync(),
                TotalMessages = await _context.ContactMessages.CountAsync(),
                UnreadMessages = await _context.ContactMessages.Where(m => !m.IsRead).CountAsync()
            };

            ViewBag.Stats = stats;

            // Fetch recent applications for the dashboard table
            var recentApplications = await _context.VolunteerApplications
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToListAsync();

            return View(recentApplications);
        }
    }
}
