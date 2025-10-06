using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Server.Entities;
using TaskManagementSystem.Server.Entities.Data;
using TaskManagementSystem.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("Test"));
builder.Services.AddScoped<ITaskService, TaskService>();

// Add CORS policy for Angular client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient",
        policy =>
        {
            policy.WithOrigins("https://localhost:52231")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Seed initial data
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        InitialDataSeeder.Seed(dbContext);
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Use CORS before other middleware that handles requests
app.UseCors("AllowAngularClient");

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
