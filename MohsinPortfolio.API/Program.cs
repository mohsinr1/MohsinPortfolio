using Microsoft.EntityFrameworkCore;
using MohsinPortfolio.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Configure ConnectionStrings:DefaultConnection before starting the API.");
}

builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
        sql.EnableRetryOnFailure(
            maxRetryCount: 2,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null)));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<PortfolioDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PortfolioWebApp", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7161",
                "http://localhost:5219",
                "https://localhost:5219")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
var app = builder.Build();

try
{
    using var scope = app.Services.CreateScope();
    if (app.Environment.IsDevelopment())
    {
        var dbContext =
            scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    var adminEmail = app.Configuration["Admin:Email"];
    var adminPassword = app.Configuration["Admin:Password"];
    if (!string.IsNullOrWhiteSpace(adminEmail) &&
        !string.IsNullOrWhiteSpace(adminPassword))
    {
        var userManager =
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await IdentitySeeder.SeedAdminAsync(
            userManager,
            adminEmail,
            adminPassword);
    }
    else if (app.Environment.IsDevelopment())
    {
        app.Logger.LogWarning(
            "Admin credentials are not configured. Set Admin:Email and Admin:Password using user secrets.");
    }
}
catch (Exception ex)
{
    app.Logger.LogWarning(
        ex,
        "Portfolio database initialization failed. Admin login and data operations will be unavailable.");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PortfolioWebApp");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
