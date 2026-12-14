using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volunteer2030.Data;
using Volunteer2030.Models;

namespace Volunteer2030.Controllers
{
    public class VolunteerApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        // This is the engine that finds your "wwwroot/uploads" folder
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IConfiguration _configuration;

        public VolunteerApplicationsController(
            ApplicationDbContext context,
            IWebHostEnvironment hostEnvironment,
            IConfiguration configuration)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
            _configuration = configuration;
        }

        // GET: VolunteerApplications
        public async Task<IActionResult> Index()
        {
            return View(await _context.VolunteerApplications.ToListAsync());
        }

        // GET: VolunteerApplications/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VolunteerApplications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ApplicantName,ApplicantEmail,CV_File")] VolunteerApplication application)
        {
            if (ModelState.IsValid)
            {
                // Logic to handle the PDF Upload
                if (application.CV_File != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    // Create a unique name for the file
                    string fileName = Guid.NewGuid().ToString() + "_" + application.CV_File.FileName;
                    string path = Path.Combine(wwwRootPath + "/uploads/", fileName);

                    // Save the file physically in the folder
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await application.CV_File.CopyToAsync(fileStream);
                    }

                    // Save the text path to the Database
                    application.CV_Path = "/uploads/" + fileName;
                }

                _context.Add(application);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(application);
        }

        // GET: VolunteerApplications/DownloadCV/5
        public async Task<IActionResult> DownloadCV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var application = await _context.VolunteerApplications.FindAsync(id);
            if (application == null || string.IsNullOrEmpty(application.CV_Path))
            {
                return NotFound();
            }

            // Construct physical path
            string wwwRootPath = _hostEnvironment.WebRootPath;
            // Ensure path separates correctly, CV_Path starts with "/uploads/"
            string filePath = Path.Combine(wwwRootPath, application.CV_Path.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            // Return file as attachment (download)
            return PhysicalFile(filePath, "application/pdf", Path.GetFileName(filePath));
        }

        // POST: VolunteerApplications/ApproveApplication/5
        [HttpPost]
        public async Task<IActionResult> ApproveApplication(int id)
        {
            var application = await _context.VolunteerApplications.FindAsync(id);
            if (application == null)
            {
                return NotFound();
            }

            // Update status
            application.Status = "Approved";
            _context.Update(application);
            await _context.SaveChangesAsync();

            // Email Notification (disabled by default in the public GitHub release)
            bool isEmailEnabled = _configuration.GetValue<bool>("Features:EnableEmailNotifications");
            if (isEmailEnabled && !string.IsNullOrWhiteSpace(application.ApplicantEmail))
            {
                try
                {
                    string? smtpHost = _configuration["EmailSettings:SmtpHost"];
                    int smtpPort = _configuration.GetValue<int>("EmailSettings:SmtpPort", 587);
                    string? senderEmail = _configuration["EmailSettings:SenderEmail"];
                    string? senderPassword = _configuration["EmailSettings:SenderPassword"];

                    if (!string.IsNullOrWhiteSpace(smtpHost) &&
                        !string.IsNullOrWhiteSpace(senderEmail) &&
                        !string.IsNullOrWhiteSpace(senderPassword))
                    {
                        using var smtpClient = new System.Net.Mail.SmtpClient(smtpHost)
                        {
                            Port = smtpPort,
                            Credentials = new System.Net.NetworkCredential(senderEmail, senderPassword),
                            EnableSsl = true,
                        };

                        using var mailMessage = new System.Net.Mail.MailMessage
                        {
                            From = new System.Net.Mail.MailAddress(senderEmail, "Volunteer2030 Admin Team"),
                            Subject = "Congratulations! Your Volunteer Application is Approved",
                            Body = $"Dear {application.ApplicantName},\n\nCongratulations! We are thrilled to inform you that your volunteer application for the Saudi Vision 2030 initiative has been APPROVED.\n\nWe look forward to working with you to achieve our goals.\n\nBest Regards,\nVolunteer2030 Admin Team",
                            IsBodyHtml = false,
                        };

                        mailMessage.To.Add(application.ApplicantEmail);
                        await smtpClient.SendMailAsync(mailMessage);
                    }
                }
                catch (Exception)
                {
                    // Silently handle email errors so approval still succeeds
                }
            }

            return RedirectToAction(nameof(Index), "AdminDashboard");
        }
    }
}