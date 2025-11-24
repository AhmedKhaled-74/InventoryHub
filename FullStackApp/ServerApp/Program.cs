// InventoryHub - ServerApp (Minimal API Back-End)
// This file was developed with assistance from Microsoft Copilot for:
// - Initial API endpoint generation (Activity 1)
// - CORS configuration debugging (Activity 2)
// - JSON structure implementation with nested objects (Activity 3)
// - Performance optimization with response caching (Activity 4)

var builder = WebApplication.CreateBuilder(args);

// Add response caching service for performance optimization
// Copilot suggested this to reduce server load and improve response times
builder.Services.AddResponseCaching();

var app = builder.Build();

// Fix CORS configuration - Resolved in Activity 2 with Copilot assistance
// Copilot helped identify the need for AllowAnyOrigin() to fix cross-origin issues
app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

// Enable response caching middleware
app.UseResponseCaching();

// Product list endpoint with caching
// Copilot assisted in adding cache headers for performance optimization
app.MapGet("/api/productlist", (HttpContext context) =>
{
    // In-memory product data - In production, this would come from a database
    // Copilot helped structure the nested JSON with Category objects (Activity 3)
    var products = new[]
    {
        new
        {
            Id = 1,
            Name = "Laptop",
            Price = 1200.50,
            Stock = 25,
            Category = new { Id = 101, Name = "Electronics" }
        },
        new
        {
            Id = 2,
            Name = "Headphones",
            Price = 50.00,
            Stock = 100,
            Category = new { Id = 102, Name = "Accessories" }
        }
    };

    // Performance optimization: Add cache headers to reduce server load
    // Copilot suggested this caching strategy to improve response times
    context.Response.Headers.CacheControl = "public, max-age=60"; // Cache for 60 seconds
    
    return Results.Ok(products);
});

app.Run();
