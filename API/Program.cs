using API.Data;
using Microsoft.EntityFrameworkCore;
using API.Repositories;
using API.Services;
using API.Interfaces;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, new string[] {} }
    });
});


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IpersonRepository, PersonRepository>();
builder.Services.AddScoped<IdonorRepository, DonorRepository>();
builder.Services.AddScoped<IpresentRepository, PresentRepository>();
builder.Services.AddScoped<IpurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IbasketRepository, BasketRepository>();
builder.Services.AddScoped<IlotteryRepository, LotteryRepository>();
builder.Services.AddScoped<IcategoryRepository, CategoryRepository>();


builder.Services.AddScoped<IpersonService, PersonService>();
builder.Services.AddScoped<IdonorService, DonorService>();
builder.Services.AddScoped<IpresentService, PresentService>();
builder.Services.AddScoped<IpurchaseService, PurchaseService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IbasketService, BasketService>();
builder.Services.AddScoped<IlotteryService, LotteryService>();
builder.Services.AddScoped<IcategoryService, CategoryService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});


var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, 
            ValidateAudience = true,
            ValidateLifetime = true, 
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"])),
            ClockSkew = TimeSpan.Zero 
        };
    });

builder.Services.AddAuthorization();

try
{
    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger(); 
        app.UseSwaggerUI(); 
    }

    app.UseSerilogRequestLogging();

    app.UseCors("AllowAll");

    app.UseHttpsRedirection(); 

    app.UseAuthentication();
    app.UseAuthorization();  

    app.MapControllers(); 

    Log.Information("The application is starting...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The application failed to start correctly.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }