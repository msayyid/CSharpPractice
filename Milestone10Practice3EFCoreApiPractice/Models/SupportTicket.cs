namespace Milestone10Practice3EFCoreApiPractice.Models;

public class SupportTicket
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = ""; // = ""; means when a new SupportTicket is created, initialize Title with an empty string instead of null
    public bool IsClosed { get; set; }

    public int UserId { get; set; } // foreign key

    public User? User { get; set; } // navigation property
    // it means: from a ticket, let me access the related User object
    // so: ticket.User -> gives access to the user related to that ticket

    public List<Tag> Tags { get; set; } = new(); // navigation property
    // SupportTicket.Tags -> all tags belonging to this ticket
}

