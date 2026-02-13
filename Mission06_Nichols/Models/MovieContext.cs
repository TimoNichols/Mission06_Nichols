using Microsoft.EntityFrameworkCore;

namespace Mission06_Nichols.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
            // This constructor allows us to pass in options when configuring the context
        }
        public DbSet<Movie> Movies { get; set; } // This represents the Movies table in the database
    }
}
