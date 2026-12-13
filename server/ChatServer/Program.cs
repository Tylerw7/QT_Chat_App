using Microsoft.EntityFrameworkCore;
using ChatServer.Data;
using Microsoft.AspNetCore.Identity;
using ChatServer.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

app.MapControllers();

app.Run();
