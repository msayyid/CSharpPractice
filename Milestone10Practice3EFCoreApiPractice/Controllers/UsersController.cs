namespace Milestone10Practice3EFCoreApiPractice.Controllers;
using Microsoft.AspNetCore.Mvc;
using Milestone10Practice3EFCoreApiPractice.Models;
using Milestone10Practice3EFCoreApiPractice.Services;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly SupportTicketService _service;

    public UsersController(SupportTicketService service)
    {
        _service = service;
        // in here we are receiving support ticket service from DI
        // and with _service we can access SupportTicket service for the business logic
        // todo 
        // i need checking in here
        
    }

    // [HttpGet]
    // public async Task<IActionResult> GetAll()
    // {
    //     return _service.g
    // }

    [HttpPost]
    public async Task<IActionResult> Create(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        var createdUser = await _service.CreateUserAsync(user);

        return Ok(createdUser);
    }
    
    
    
    
    
    // get a user with their tickets
    [HttpGet("{id}/with-tickets")]
    public async Task<IActionResult> GetWithTickets(int id)
    {
        var user = await _service.GetUserWithTicketsAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user); // so in here alternatively, we will have user.SupportTickets, and we could iterate this and get every ticket a user has??
        // this should be in UsersController, makes sense 
    }
    
    
}