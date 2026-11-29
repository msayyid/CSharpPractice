namespace Milestone10Practice3EFCoreApiPractice.Controllers;
using Microsoft.AspNetCore.Mvc;
using Milestone10Practice3EFCoreApiPractice.Models;
using Milestone10Practice3EFCoreApiPractice.Services;

[ApiController]
[Route("/tags")]
public class TagsController : ControllerBase
{
    private readonly SupportTicketService _service;

    public TagsController(SupportTicketService service)
    {
        _service = service;
    }
    
    // create tag
    [HttpPost]
    public async Task<IActionResult> CreateTag(Tag tag)
    {
        if (string.IsNullOrWhiteSpace(tag.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        var createdTag = await _service.CreateTagAsync(tag);
        return Ok(createdTag);
    }
}