using GestaoResiduos.API.Data;
using GestaoResiduos.API.Middleware;
using GestaoResiduos.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        opts.JsonSerializerOptions.MaxDepth = 64;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
var sqliteConnection = builder.Configuration.GetValue<string>("SqliteConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (builder.Environment.IsDevelopment() && !string.IsNullOrEmpty(sqliteConnection))
    {
        options.UseSqlite(sqliteConnection);
    }
    else
    {
        options.UseSqlServer(defaultConnection);
    }
});

var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings.GetValue<string>("SecretKey") ?? "your-secret-key-change-in-production-min-32-chars!";
var issuer = jwtSettings.GetValue<string>("Issuer") ?? "GestaoResiduosAPI";
var audience = jwtSettings.GetValue<string>("Audience") ?? "GestaoResiduosClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });


builder.Services.AddScoped<IPontoColetaService, PontoColetaService>();
builder.Services.AddScoped<IColetaService, ColetaService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Global exception handling middleware (ensure it's early in the pipeline)
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// NOTE: Seeding and migrations are not applied automatically at startup here.
// Tests use a custom WebApplicationFactory that applies migrations and runs
// the conditional DataSeeder before executing integration tests.
app.Run();


public partial class Program { }
