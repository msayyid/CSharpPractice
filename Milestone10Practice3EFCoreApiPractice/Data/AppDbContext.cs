namespace Milestone10Practice3EFCoreApiPractice.Data;
using Microsoft.EntityFrameworkCore;
using Milestone10Practice3EFCoreApiPractice.Models;

public class AppDbContext : DbContext 
// AppDbContext IS a DbContext
// Ef Core gives us DbContext, and we make our app's specific version: AppDbContext
// Why? because our context needs to know what data our app has.
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    // AppDbContext receives its database configuration from somewhere else
    // it includes things like: use sqlite,  database: supporttickets.db
    // the configuration comes from program.cs
    // and  : base(options) means:
    // pass those options to the parent DbContext class
    
    // DbContextOptions<AppDbContext>
    // = configuration for AppDbContext
    //
    // : base(options)
    // = give that configuration to EF Core's DbContext
    // -- : base(options) means:
    // -- call the DbContext constructor and give it these database options
    // ________________________________________________________
    
    public DbSet<SupportTicket> SupportTickets { get; set; } = null!; // SupportTickets table/data

    public DbSet<User> Users { get; set; } = null!; // Users table/data -> C# / EF Core access point to the Users table/data
    // the real table physically exists inside: supporttickets.db
    // DbSet<User> is EF Core's C# representation/interface for working with that data

    public DbSet<Tag> Tags { get; set; } = null!; // EF Core access point to Tags data
    // for this simple many-to-many relationship, EF Core can automatically creat the junction table for us
    // because it sees both entities, and their navigation properties
}