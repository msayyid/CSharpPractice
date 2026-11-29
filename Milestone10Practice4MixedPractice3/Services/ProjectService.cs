using Milestone10Practice4MixedPractice3.Data;

namespace Milestone10Practice4MixedPractice3.Services;

public class ProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    } // basically we declared a Appdbcontext field, then the contsructor actually brings the configured Appdbcontext and assigns it to ours
    // this way we get to have access to the database, i need confirmation in here --- all good and correct
}