using Microsoft.EntityFrameworkCore;
using PMS_API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register Entity Framework Core Database Context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Configure Swagger / OpenAPI documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Product Management System (PMS) REST API",
        Version = "v1",
        Description = "ASP.NET Core Web API with Entity Framework Core & MSSQL for product catalog management."
    });
});

var app = builder.Build();

// Serve static files from wwwroot (enables viewing uploaded product photos)
app.UseStaticFiles();

// Enable Swagger UI middleware
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PMS API v1");
    c.RoutePrefix = "swagger";
});

// Auto-initialize database and seed initial products if needed
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    await DbInitializer.InitializeAsync(context, env, logger);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Root route redirect to Swagger documentation
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
