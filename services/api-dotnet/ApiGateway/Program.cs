var builder = WebApplication.CreateBuilder(args);

// Add services to the container (we will add database/security services here later)
var app = builder.Build();

// This is our very first endpoint!
app.MapGet("/", () => new { 
    Message = "SecureCloud Sentinel API is running!", 
    Status = "Healthy",
    Timestamp = DateTime.UtcNow 
});

app.Run();