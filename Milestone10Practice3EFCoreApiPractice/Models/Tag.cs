namespace Milestone10Practice3EFCoreApiPractice.Models;

public class Tag
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public List<SupportTicket> SupportTickets { get; set; } = new(); // navigation property
    // Tag.SupportTickets -> all tickets using this tag
}