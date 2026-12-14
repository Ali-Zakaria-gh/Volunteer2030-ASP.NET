using Microsoft.SemanticKernel;
using System.ComponentModel;
using Volunteer2030.Data;
using Volunteer2030.Models;
using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace Volunteer2030.Plugins
{
    public class VolunteerPlugin
    {
        private readonly ApplicationDbContext _context;

        public VolunteerPlugin(ApplicationDbContext context)
        {
            _context = context;
        }

        [KernelFunction("GetOpportunities")]
        [Description("Gets a list of all available volunteer opportunities. Call this when the user asks what opportunities are available, or what they can volunteer for.")]
        public async Task<string> GetOpportunitiesAsync()
        {
            var opportunities = await _context.Opportunities.ToListAsync();
            
            if (opportunities == null || !opportunities.Any())
            {
                return "There are no volunteer opportunities available right now.";
            }

            var sb = new StringBuilder();
            sb.AppendLine("Here are the currently available volunteer opportunities:");
            foreach (var opp in opportunities)
            {
                sb.AppendLine($"- ID: {opp.OppID}, Title: '{opp.Title}', Club: '{opp.ClubName}', Details: '{opp.Description}', Seats: {opp.AvailableSeats}");
            }

            return sb.ToString();
        }

        [KernelFunction("RegisterVolunteer")]
        [Description("Registers a volunteer for an opportunity and sends a confirmation email. Use this ONLY when the user explicitly agrees to register for a specific opportunity and provides their full name and email address.")]
        public async Task<string> RegisterVolunteerAsync(
            [Description("The full name of the volunteer")] string name,
            [Description("The email address of the volunteer")] string email,
            [Description("The integer ID of the opportunity they want to register for")] int oppId)
        {
            try
            {
                // Verify the opportunity exists
                var opportunity = await _context.Opportunities.FindAsync(oppId);
                if (opportunity == null)
                {
                    return $"Error: Could not find an opportunity with ID {oppId}.";
                }

                var application = new VolunteerApplication
                {
                    ApplicantName = name,
                    ApplicantEmail = email,
                    Status = "Pending"
                };

                _context.VolunteerApplications.Add(application);
                await _context.SaveChangesAsync();

                // Email notifications are disabled in this public GitHub release.
                // To re-enable, inject IConfiguration and read SMTP credentials from User Secrets or environment variables.

                return $"Successfully registered {name} for '{opportunity.Title}'. (Note: Email notifications are disabled in this public release.)";
            }
            catch (Exception ex)
            {
                return $"Failed to register due to a system error: {ex.Message}";
            }
        }
    }
}
