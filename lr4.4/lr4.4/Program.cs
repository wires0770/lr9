using lr4._4.Data;
using lr4._4.Models;
using lr4._4.Repositories;
using lr4._4.Services;

var builder = WebApplication.CreateBuilder(args);

// Mongo + Repository + Service
builder.Services.AddScoped<IRepository<Student>, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();