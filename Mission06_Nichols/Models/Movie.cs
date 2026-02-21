using System.ComponentModel.DataAnnotations;

namespace Mission06_Nichols.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        public int? CategoryId { get; set; } // Making CategoryId a FK
        [Required]
        public string? Title { get; set; }
        [Required]
        [Range(1888, 9999, ErrorMessage = "Year must be after 1888")] // Validating year range
        public int Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }
        [Required]
        public bool Edited { get; set; }

        public string? LentTo { get; set; } // Nullable

        [Required]
        public bool CopiedToPlex { get; set; }

        [StringLength(25)] // Limits to 25 characters
        public string? Notes { get; set; } // Nullable
    }
}
