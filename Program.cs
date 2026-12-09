using StudentDataService.Services;
using StudentDataService.Data;
using StudentDataService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<StudentRepository>();
builder.Services.AddSingleton<DatabaseConnection>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

// Map controller endpoints
app.MapControllers();

app.MapGet("/api/test-db", (DatabaseConnection db) =>
{
    try
    {
        using var connection = db.CreateConnection();

        connection.Open();

        return Results.Ok("Database connected successfully!");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();
