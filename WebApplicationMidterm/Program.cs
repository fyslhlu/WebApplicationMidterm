using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UMS.BLL.Services;
using UMS.DAL.data;
using UMS.DAL.Data;
using UMS.DAL.Repos;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DAL
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// BLL
builder.Services.AddScoped<IStudentService, StudentService>();

// Add services to the container.
builder.Services.AddControllers();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
