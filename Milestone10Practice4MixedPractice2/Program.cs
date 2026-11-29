using Microsoft.EntityFrameworkCore;
using Milestone10Practice4MixedPractice2.Data;

var builder = WebApplication.CreateBuilder(args);

// basically we need to register dbcontext with DI
// and tell EF to use sqlite
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
}); // in here i looked as well

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

// my actions from creating the new project
// install the packages
// 1.
// dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"

// dotnet add package Microsoft.EntityFrameworkCore.Design --version "10.*"
// packages installed

// 2. 
// models dir created
// Books entity created

// 3.
// data dir created
// appdbcontext created and set up
// dbset<> set up as well


// 4. appsettings.json
// this one i looked at the code, because i simply have not memorized the syntax yet


// 5. register appdbcontext in program through DI
// registered

// 6. create the migration