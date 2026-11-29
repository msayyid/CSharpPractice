using Microsoft.AspNetCore.Mvc.Filters;

namespace Milestone10Practice3EFCoreApiPractice.Services;
using Microsoft.EntityFrameworkCore;
using Milestone10Practice3EFCoreApiPractice.Models;
using Milestone10Practice3EFCoreApiPractice.Data;

public class SupportTicketService
{
    private readonly AppDbContext _context; 
    // _context.Users for example means: through EF Core, access/query/change the data stored in the Users table

    public SupportTicketService(AppDbContext context)
    {
        _context = context;
    }
    // SupportTicketService -> needs AppDbContext -> DI provides it

    public async Task<List<SupportTicket>> GetAllAsync()
    {
        return await _context.SupportTickets.ToListAsync();
    }
    
    // get by id
    public async Task<SupportTicket?> GetByIdAsync(int id)
    {
        return await _context.SupportTickets
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    
    // create
    public async Task<SupportTicket?> CreateAsync(SupportTicket ticket)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == ticket.UserId);
            // AnyAsync() means:
            // does at least one matching row exist?
            
            if (!userExists)
            {
                return null;
            }
            
        _context.SupportTickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }
    
    // update
    public async Task<SupportTicket?> UpdateAsync(int id, SupportTicket updatedTicket)
    {

        var existingTicket = await _context.SupportTickets.FirstOrDefaultAsync(t => t.Id == id);
        if (existingTicket is null)
        {
            return null;
        }

        existingTicket.Title = updatedTicket.Title;
        existingTicket.IsClosed = updatedTicket.IsClosed;
        existingTicket.Category = updatedTicket.Category;

        await _context.SaveChangesAsync();

        return existingTicket;
    }

    
    // delete
    public async Task<bool> DeleteAsync(int id) // question: Task bool, in here means return type correct? and what did task mean? explain please
                                                // yes, basically
                                                // Task<bool> -> async operation that will later give bool
                                                // await -> wait for ti and get the bol
    {
        var ticket = await _context.SupportTickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null)
        {
            return false;
        }

        _context.SupportTickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return true;
    }
    
    
    
    // create a user first
    public async Task<User> CreateUserAsync(User user)
    {
        _context.Users.Add(user); // question: why does Users in here have add method, i mean it is not a list is it? it is a DbSet correct? meaning the refrence to teh table, so it has just c sharp like Add() ???
        // answered, correct it is not a list
        // it's EF core's c# access point for working with the Users table/data
        // DbSet<T> provides methods such as: Add(), Remove(), Where(), FirstOrDefaultAsync(), AnyAsync()
        // so: _context.Users.Add(user); means:
        // EF Core, track this User as a new entity that needs to be inserted into the Users table
        
        
        await _context.SaveChangesAsync();
        return user;
    }
    
    // 2. get ticket with its user
    public async Task<SupportTicket?> GetByIdWithUserAsync(int id)
    {
        var ticket = await _context.SupportTickets
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);
        
        // Include() is for navigation properties (User User), not foreign-key values 

        // if (ticket == null)
        // {
        //     return null;
        // }

        return ticket; // i m very much not sure in this method i will be honest
        // in here tho, ticket does have ticket.User and ticket.UserId, so id is its foreign key, and user an object? so teh object User gets attached to ticket as its property and that way we can access like the user's data? like ticket.User.Name for example???
        // -- answered -- this is correct!!!
    }  
    
    
    // 3. get user with their tickets
    public async Task<User?> GetUserWithTicketsAsync(int id)
    {
        var user = await _context.Users
            .Include(u => u.SupportTickets) // from what i understand or mostly assume, include just makes sure to include the ticket as well, but after this user only has user.SupportTickets list, does it contain the actual ticket objects because we used include()????
            // -- answered -- this is basically correct as well: when you load the User, also load the actual related SupportTicket objects into their SupporTickets navigation property
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return null;
        }

        return user;
        // in here as well, not confident at all
        // do we just leaev the returng type as it is, or should it be different?
        // -- asnwered -- the return types does not change, it says what it is, and the navigation property handles the related entities
        // or because User has its supporttickets attribute/list, it just coutns
        // just like any other attribute of it? like Name, Category for SupportTicket???
        // -- answered -- yes correct
        // SupportTickets in User -> navigation property representing related entities
    }
    
    
    
    // create a tag
    public async Task<Tag> CreateTagAsync(Tag tag)
    {
        _context.Tags.Add(tag);

        await _context.SaveChangesAsync();
        return tag;
    }
    
    // attach a tag to a ticket
    public async Task<bool> AddTagToTicketAsync(int ticketId, int tagId)
    {
        var ticket = await _context.SupportTickets
            .Include(t => t.Tags) // use the relationship/junction table to load the related tag objects
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket is null)
        {
            return false;
        }

        var tag = await _context.Tags
            // .Include(t => t.SupportTickets) // why do we not need to do this both ways?
            // answered -------//////999u8rq9w8eur09w8eurw0e8
            // because ticket.Tags.Add(tag); is enough to establish the relationship
            // we would only need it, if we actually wanted to load and access the tickets already related to that tag
            .FirstOrDefaultAsync(t => t.Id == tagId);

        if (tag is null)
        {
            return false;
        }

        ticket.Tags.Add(tag);

        await _context.SaveChangesAsync();
        return true;
        // ---??????????
        // correct me in here:
        // so we basically, loaded ticket.Tags, meaning we loaded the junction table
        // and then we found the tag from the table, and then attached it to ticket.Tags
        // is that it????
        // answered !!!!!
        // Include(t => t.Tags) laods the related Tag objects.
        // EF uses the junction table behind the scenes
        // 
        // ticket.Tags.Add(tag) adds a new relationship,
        // and SaveChangesAsync() inserts that relationship
        // into the SupportTicketTag junction table

        // -----:????
        // question again: so this way, ticket 1's tags will have lets say tag 2
        // but will tag 2's tickets have 1? 
        // is this done automatically or something?
        // -----rqwr4798237409238 ANSWERED:
        // the relationship works both ways in the database
        // but if we later want tag.SupportTickets to contain
        // the actual ticket objects, we need to laod them
        // using Include(t => t.SupportTickets);
    }
    
    
    // load a ticket with its tags

    public async Task<SupportTicket?> GetTicketWithTagsAsync(int id)
    {
        return await _context.SupportTickets
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    // one mroe question
    // _____??????
    // we have only one service, is that normal? or is it for our learning only?
    // does every like class/controller have its own service???
    // answered !!!! ----- 
    // no, in a more realistic project we'd have difference services for each
    // - better rule:
    // split services by responsibility/domain, not simply because a controller exists
    
}