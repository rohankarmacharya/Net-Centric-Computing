using Microsoft.EntityFrameworkCore;
using WebApp4ByRohan.Data;
using WebApp4ByRohan.Models;

var builder = WebApplication.CreateBuilder(args);

// Register services for dependency injection
builder.Services.AddControllersWithViews();

// Register ProductRepository as a transient service
builder.Services.AddTransient<ProductRepository>();

// Optionally, configure the DbContext if you are using Entity Framework (ensure your DbContext is properly set up)
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
