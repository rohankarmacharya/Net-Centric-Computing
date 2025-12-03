using Microsoft.AspNetCore.Mvc;
using WebApp1ByRohan.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); // Add MVC services

// Set up the API versioning (if needed)
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
});

// Add Swagger for API documentation (optional)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Enable routing and authorization
app.UseAuthorization();

// Set up the default route for MVC controller actions
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=MyRazorPage}/{id?}");

// Run the application
app.Run();
