using Microsoft.AspNetCore.Components.Infrastructure;
using Microsoft.EntityFrameworkCore; 
using Milestone10Practice4MixedPractice3.Data;
using Milestone10Practice4MixedPractice3.Models;
using Milestone10Practice4MixedPractice3.Services;

var builder = WebApplication.CreateBuilder(args);

// We use Scoped because EmployeeService depends on AppDbContext,
// which is also scoped by default.
//
// Each HTTP request gets its own service and database context,
// keeping its database operations and tracked changes separate.
builder.Services.AddScoped<EmployeeService>(); 
// singleton = One instance for the application's lifetime
// scoped = one instance per HTTP request
// transient = a new instance each time it is resolved
// i need a better/ simpler explanation on why we are using scoped

// here, before i look at any code: we need to register dbcontext with DI
// wher ewe also tell ef core to use sqlite
// after looking at the code: we also need to tell like the source fo the data base kidna thing
// which is in appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


// register the services needed for controller-based APIs
builder.Services.AddControllers(); // enabling controller support in our application


// register ProjectService with DI
// scoped means one service instance per HTTP request
builder.Services.AddScoped<ProjectService>(); // this tells the DI container:
// how to provide ProjectService when another class requests it
// to create one instance per HTTP request (when needed)

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// map controller routes to HTTP endpoints
app.MapControllers();

app.Run();
// for the appsettings .josn i did look at the previous code, but i knew the idea, the db source goes in there



// section 2 - CRUD, Async Queries and Change Tracking