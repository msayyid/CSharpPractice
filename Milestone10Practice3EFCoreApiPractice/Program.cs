using Microsoft.EntityFrameworkCore;
using Milestone10Practice3EFCoreApiPractice.Data;
using Milestone10Practice3EFCoreApiPractice.Services;

using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<SupportTicketService>(); // register SupportTicketService with DI
// Scoped -> one service instance per HTTP request

builder.Services.AddDbContext<AppDbContext>(options => // register AppDbContext with DI and configure it
{
    options.UseSqlite( // configure AppDbContext to use SQLite
        builder.Configuration.GetConnectionString("DefaultConnection") // find the database connection information from appsettings.json
    );
});

builder.Services.AddControllers() // Add/register the services ASP.NET Core needs for controller-based APIs
        .AddJsonOptions(options =>
        {
                options.JsonSerializerOptions.ReferenceHandler =
                        ReferenceHandler.IgnoreCycles;
        }); // this tells json: if you encounter a relationship that loops back to an object you've already serialized, don't keep following it forever
// -> enable/setup controller functionality
/*
builder.services.addbcontext<appdbcontext>()
means:
register AppDbContext with ASP.NET Core's Dependency Injection system
// we are saying DI:
my application uses AppDbContext

-- 
options.UseSqlite()

-- GetConnectionString("DefaultConnection") means:
go into application configuration and find the connection string named DefaultConnection


// full connection flow
   appsettings.json
   
   "DefaultConnection"
   "Data Source=supporttickets.db"
   
           ↓
   
   Program.cs
   
   AddDbContext<AppDbContext>
   UseSqlite(connection string)
   
           ↓
   
   Dependency Injection
   
           ↓
   
   AppDbContext
   
           ↓
   
   DbSet<SupportTicket>
   
           ↓
   
   SQLite database

 */



var app = builder.Build();

app.MapControllers(); // find the routes defined by controller attributes and connect them to HTTP routing
// expose/connect controller routes

app.MapGet("/", () => "Hello World!");


app.Run();


/*
the goal is:
ASP.NET application -> creates/manages AppDbContext -> AppDbContext -> EF Core -> SQLite database


-- mental picture for now:

appsettings.json -> where is my database?

program.cs -> register/configure AppDbContext with DI

AppDbContext -> my application's gateway to the database

DbSet<SupportTicket> -> SupportTicket data/table

EF Core -> translates C# operations to SQL

SQLite -> actual database
*/



/*
Program.cs
→ creates configuration/options

DI
→ gives options to AppDbContext.

AppDbContext constructor
→ passes options to parent DbContext.

DbContext
→ now knows how to connect/use SQLite
*/

// Lesson 11 - EF Core-Backed Service


// ------------------------------------------------

// Models
//         → describe the data shape
//         → e.g. SupportTicket
//
// Controllers
//         → handle HTTP requests/responses
//
// Services
//         → contain application/business logic
//
// Data
//         → database access setup
//         → AppDbContext / EF Core

// ------------------------------------------------



// ------------------------------------------------

// DI builds the chain for us:
// Controller asks for SupportTicketService
//         ↓
// DI creates/provides SupportTicketService
//         ↓
// SupportTicketService needs AppDbContext
//         ↓
// DI provides AppDbContext too
//
// That is one of the nicest parts of DI.

// ------------------------------------------------




// IMPORTANT ARCHITECTURE PICTURE:
// HTTP
//         ↓
// Controller
//         ↓
// Service
//         ↓
// AppDbContext
//         ↓
// EF Core
//         ↓
// SQLite




// Lesson 12 - Update + Delete through Service and Controller


// Lesson 13 - test the full EF Core API




// Lesson 14 - EF Core Relationships

// question - regarding migration: so we need to create migrations whenever we make changes to the database?
// like as in structural change, add another table, or remove a table, a junction table etc...???


// Lesson 15 - Creating related data + Include()


// Lesson 16 - Handle related data in the controller



// Lesson 17 - Many-to-Many in EF Core

// new model structure -> new migration -> database update



// Lesson 18 - Use the many-to-many relationship

// 1. create a tag
// 2. attach a tag to a supportticket
// 3. load a supportticket with its tags


// Include(...)
// -> load related objects

// navigation property
// -> C# way to move between related objects

// junction table
// -> actual database structure storing many-to-many relationships

