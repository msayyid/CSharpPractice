namespace Milestone10Practice3EFCoreApiPractice.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = ""; // this means set it to "", not null

    public List<SupportTicket> SupportTickets { get; set; } = new(); // navigation property
    // one user can be related to many SupportTickets
    // this is called a NAVIGATION PROPERTY.
    
    // Navigation Property => a C# property that lets us navigate between related entities.
    // user.SupportTickets means give me the tickets related to this user
}