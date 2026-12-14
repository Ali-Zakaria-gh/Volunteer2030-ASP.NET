using Microsoft.AspNetCore.Mvc;
using Volunteer2030.Data;
using Volunteer2030.Models;
using System.Net;
using System.Net.Mail;

namespace Volunteer2030.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ContactController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Contact
        public IActionResult Index()
        {
            return View();
        }

        // POST: Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index([Bind("Name,Email,Subject,Message")] ContactMessage contact)
        {
            if (ModelState.IsValid)
            {
                // 1. Save to Database
                contact.CreatedDate = DateTime.Now;
                _context.Add(contact);
                await _context.SaveChangesAsync();

                // 2. Email Notifications (disabled by default in the public GitHub release)
                bool isEmailEnabled = _configuration.GetValue<bool>("Features:EnableEmailNotifications");
                if (isEmailEnabled)
                {
                    try
                    {
                        string? smtpHost = _configuration["EmailSettings:SmtpHost"];
                        int smtpPort = _configuration.GetValue<int>("EmailSettings:SmtpPort", 587);
                        string? senderEmail = _configuration["EmailSettings:SenderEmail"];
                        string? senderPassword = _configuration["EmailSettings:SenderPassword"];
                        string? adminEmail = _configuration["EmailSettings:AdminEmail"];

                        if (!string.IsNullOrWhiteSpace(smtpHost) &&
                            !string.IsNullOrWhiteSpace(senderEmail) &&
                            !string.IsNullOrWhiteSpace(senderPassword))
                        {
                            using var smtpClient = new SmtpClient(smtpHost)
                            {
                                Port = smtpPort,
                                Credentials = new NetworkCredential(senderEmail, senderPassword),
                                EnableSsl = true,
                            };

                            if (!string.IsNullOrWhiteSpace(adminEmail))
                            {
                                using var adminMailMessage = new MailMessage
                                {
                                    From = new MailAddress(senderEmail, "Volunteer2030 System"),
                                    Subject = $"New Contact Message: {contact.Subject}",
                                    Body = $"You have received a new message from the Volunteer2030 Contact Form.\n\n" +
                                           $"Sender Name: {contact.Name}\n" +
                                           $"Sender Email: {contact.Email}\n" +
                                           $"Subject: {contact.Subject}\n\n" +
                                           $"Message Details:\n{contact.Message}",
                                    IsBodyHtml = false,
                                };
                                adminMailMessage.To.Add(adminEmail);
                                await smtpClient.SendMailAsync(adminMailMessage);
                            }

                            if (!string.IsNullOrWhiteSpace(contact.Email))
                            {
                                using var userMailMessage = new MailMessage
                                {
                                    From = new MailAddress(senderEmail, "Volunteer2030 Team"),
                                    Subject = "Thank you for contacting Volunteer2030!",
                                    Body = $"Dear {contact.Name},\n\nWe have received your message regarding '{contact.Subject}'. Our team will get back to you shortly.\n\nBest Regards,\nVolunteer2030 Team",
                                    IsBodyHtml = false,
                                };
                                userMailMessage.To.Add(contact.Email);
                                await smtpClient.SendMailAsync(userMailMessage);
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // Silently ignore SMTP errors so the contact submission still succeeds
                    }
                }

                TempData["SuccessMessage"] = "Your message has been saved successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(contact);
        }
    }
}
