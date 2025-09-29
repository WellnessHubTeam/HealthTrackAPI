using Microsoft.EntityFrameworkCore;
using HealthTrackAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// DbContext → SQL Server / Azure SQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

// OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // /swagger/v1/swagger.json
    app.UseSwaggerUI();    // /swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();