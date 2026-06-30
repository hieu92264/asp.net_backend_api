using Microsoft.EntityFrameworkCore;
using MiddleAspNet.Core.Persistence;
using MiddleAspNet.Modules.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//connect to MySQL database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
var serverVersion = new MySqlServerVersion(
    new Version(8, 4, 3)
);
builder.Services.AddDbContext<AppDbContext>(

    options => { options.UseMySql(connectionString, serverVersion); }
    );
// end of database connection

// register modules Dependency Injection
builder.Services.AddAuthModule();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
