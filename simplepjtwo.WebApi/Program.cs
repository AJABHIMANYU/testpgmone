using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql;
using simplepjtwo.WebApi.Data;
using simplepjtwo.WebApi.Repositories;
using simplepjtwo.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 21))));

// Register repositories
builder.Services.AddScoped<IDept_empRepository, Dept_empRepository>();
builder.Services.AddScoped<ISalary_historyRepository, Salary_historyRepository>();
builder.Services.AddScoped<IStudentsRepository, StudentsRepository>();
builder.Services.AddScoped<IEmployees_logRepository, Employees_logRepository>();

// Register services
builder.Services.AddScoped<IStandaloneService, StandaloneService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
