using Microsoft.EntityFrameworkCore;
using WebAPI.EFCore;
using WebAPI.Repositories;
using WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ProductsContext>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Kafka producer for publishing product events
builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();

builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply EF Core migrations on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        var db = services.GetRequiredService<ProductsContext>();
        logger.LogInformation("Applying pending migrations (if any) to the database...");
        db.Database.Migrate();
        logger.LogInformation("Database migrations applied successfully.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while applying migrations.");
        // If you prefer to stop the app when migrations fail, uncomment the following line:
        // throw;
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebAPI v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();