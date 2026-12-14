using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volunteer2030.Models; // Add this to recognize the Opportunity model

namespace Volunteer2030.Data
{
    // This class handles the connection between your code and SQL Server
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This property links your C# model to the Database table
        // This is essential for the Retrieve, Add, Update, and Delete requirements
        public DbSet<Opportunity> Opportunities { get; set; }
        public DbSet<VolunteerApplication> VolunteerApplications { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}