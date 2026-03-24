using UserApi.Interfaces;
using UserApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Swagger UI
}

// app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => "User API is running...");

app.Run();