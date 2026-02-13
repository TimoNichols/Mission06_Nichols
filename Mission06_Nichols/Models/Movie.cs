using System.ComponentModel.DataAnnotations;

namespace Mission06_Nichols.Models
{
    public class Movie
    {
        [Key]
        public int MovieID { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public int Year { get; set; }
        [Required]
        public string Director { get; set; }
        [Required]
        public string Rating { get; set; }
        
        public bool? Edited { get; set; } // The '?' allows this to be null

        public string? LentTo { get; set; } // Nullable

        [StringLength(25)] // Limits to 25 characters
        public string? Notes { get; set; } // Nullable
    }
}
