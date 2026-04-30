using System.Text;
using ForecourtEPOS.Application.Interfaces;
using ForecourtEPOS.Infrastructure.Data;
using ForecourtEPOS.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Require authentication on all controllers by default
builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Forecourt EPOS API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Enter: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// SQLite database (local forecourt data)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=forecourt.db";
builder.Services.AddDbContext<ForecourtDbContext>(opts =>
    opts.UseSqlite(connectionString));

// EvoBos2 SQL Server database
var evoBos2Connection = builder.Configuration.GetConnectionString("EvoBos2")
    ?? "Server=DESKTOP-QOQ7DHK\\SQLEXPRESS01;Database=EvoBos2;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<EvoBos2DbContext>(opts =>
    opts.UseSqlServer(evoBos2Connection));

// Services
builder.Services.AddScoped<IFuelService, FuelService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IReportService, ReportService>();

// JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

builder.Services.AddAuthorization();

// CORS for Blazor client
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Auto-migrate on startup and seed initial users
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ForecourtDbContext>();
    db.Database.Migrate();
    await UserSeeder.SeedAsync(db);

    var evoBos2Db = scope.ServiceProvider.GetRequiredService<EvoBos2DbContext>();
    await EvoBos2DataSeeder.SeedAsync(evoBos2Db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Forecourt EPOS API v1"));
}

app.UseCors();

// Serve Blazor frontend from wwwroot
// Add MIME types for Blazor WASM framework files that ASP.NET Core doesn't map by default
var contentTypeProvider = new FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".dat"] = "application/octet-stream";
contentTypeProvider.Mappings[".blat"] = "application/octet-stream";
contentTypeProvider.Mappings[".pdb"] = "application/octet-stream";
contentTypeProvider.Mappings[".wasm"] = "application/wasm";

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypeProvider });

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Fallback to index.html for Blazor client-side routing
app.MapFallbackToFile("index.html");

app.Run();
