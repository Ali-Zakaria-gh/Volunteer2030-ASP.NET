using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http; // Required for IFormFile

namespace Volunteer2030.Models
{
    // This model handles the volunteer registration and CV upload
    public class VolunteerApplication
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Applicant Name is required")]
        public string? ApplicantName { get; set; } // Added '?' to handle nullable warnings

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? ApplicantEmail { get; set; }

        public string Status { get; set; } = "Pending";

        // This property saves the file location in the Database
        public string? CV_Path { get; set; }

        [NotMapped] // This ensures the property is not created in the DB table
        [Display(Name = "Upload CV (PDF)")]
        public IFormFile? CV_File { get; set; } 
    }
}