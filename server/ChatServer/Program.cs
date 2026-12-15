using Microsoft.EntityFrameworkCore;
using ChatServer.Data;
using Microsoft.AspNetCore.Identity;
using ChatServer.Models;
using ChatServer.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

// Chat api


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<TokenService>();

var app = builder.Build();

app.MapControllers();

app.Run();
