using System.ComponentModel.DataAnnotations;

namespace Volunteer2030.Models
{
    // This model represents the Opportunities table for CRUD operations
    public class Opportunity
    {
        [Key]
        public int OppID { get; set; }

        [Required(ErrorMessage = "Title is required")] // Validation Requirement
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")] // Validation Requirement
        public string Description { get; set; }

        [Display(Name = "Club Name")]
        public string ClubName { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; }

        [Range(1, 500, ErrorMessage = "Seats must be between 1 and 500")] // Validation Requirement
        public int AvailableSeats { get; set; }
    }
}