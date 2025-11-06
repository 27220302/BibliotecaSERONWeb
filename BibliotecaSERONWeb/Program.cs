using Microsoft.EntityFrameworkCore;
using BibliotecaSERONWeb.Infrastructure.Persistence;
using BibliotecaSERONWeb.Domain.Interfaces;
using BibliotecaSERONWeb.Mapping;
using AutoMapper;
using BibliotecaSERONWeb.Infrastructure.Seeding;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Determine persistence: environment variable PERSISTENCE=InMemory|SQLite|SqlServer or appsettings DefaultConnection
// Default to SQLite in this environment so app runs without additional setup
var persistence = builder.Configuration["PERSISTENCE"] ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? "SQLite";
if (persistence.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<BibliotecaDbContext>(options => options.UseInMemoryDatabase("BibliotecaDb"));
}
else if (persistence.Equals("SQLite", StringComparison.OrdinalIgnoreCase) || (persistence.Contains(".db")))
{
    var dbPath = Path.Combine(builder.Environment.ContentRootPath, "biblioteca.db");
    builder.Services.AddDbContext<BibliotecaDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
}
else
{
    builder.Services.AddDbContext<BibliotecaDbContext>(options => options.UseSqlServer(persistence));
}

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<BibliotecaDbContext>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// UnitOfWork
builder.Services.AddScoped<IUnitOfWork, BibliotecaSERONWeb.Infrastructure.Repositories.UnitOfWork>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure database created and seed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<BibliotecaDbContext>();
        // EnsureCreated to avoid needing migrations in this environment
        context.Database.EnsureCreated();
        await DataSeeder.SeedAsync(context, services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating or seeding the database.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.DocumentTitle = "Biblioteca API"; c.RoutePrefix = "swagger"; });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
