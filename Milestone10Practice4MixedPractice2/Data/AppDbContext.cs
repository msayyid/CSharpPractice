namespace Milestone10Practice4MixedPractice2.Data;
using Microsoft.EntityFrameworkCore;
using Milestone10Practice4MixedPractice2.Models;


public class AppDbContext : DbContext
{
    // receive db configuration from DI
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) // pass options ot the parent DbContext
    {
        
    }

    public DbSet<Book> Books { get; set; } = null!;  // this basically gives as access to use Books table
    // in here half, half, like i knew what needed to be done, but haven't memorized the syntax
    
    // access point to the Authors table
    public DbSet<Author> Authors { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // explicitly map the Book entity to the existing table
        // prevent unnecessary table renaming during migration
        modelBuilder.Entity<Book>().ToTable("books");
    }
}