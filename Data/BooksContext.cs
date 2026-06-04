using efcore.Model;
using Microsoft.EntityFrameworkCore;

namespace efcore.Data
{
    public class BooksContext:DbContext
    {
       
        public BooksContext(DbContextOptions<BooksContext> options) : base(options) { 
        
        }

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //one to one relationship between Country and Capital
            modelBuilder.Entity<Country>()
                .HasOne(country => country.capital)
                .WithOne(capital=>capital.country)
                .HasForeignKey<Capital>(cap=>cap.CountryId)
                ;
 
        }

        public DbSet<Book> books { get; set; }

        public DbSet<Country> countries { get; set; }

        public DbSet<Capital> capitals { get; set; }
    }
}
