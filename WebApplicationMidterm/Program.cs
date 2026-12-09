using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UMS.BLL.Services;
using UMS.DAL.data;
using UMS.DAL.repos;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IStudentRepository, StudentRepository>();


builder.Services.AddScoped<IStudentService, StudentService>();


builder.Services.AddControllers();



builder.Services.AddControllers();
 https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
