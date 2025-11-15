using Microsoft.EntityFrameworkCore;
using WeatherApplication.Api;
using WeatherApplication.Api.Data;
using WeatherApplication.Api.Profiles;
using WeatherApplication.Api.Repositories;
using WeatherApplication.Api.Repositories.Abstractions;
using WeatherApplication.Api.Services;
using WeatherApplication.Api.Services.Abstractions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// For seeding
builder.Services.AddScoped<SeedDb>();

// Register Db
var connString = builder.Configuration.GetValue<string>("ConnectionStrings:Sqlite") ?? "Data Source=xtramile.db";
builder.Services.AddDbContext<WeatherDbContext>(opt => opt.UseSqlite(connString));

// Register repositories
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<IWeatherRepository, WeatherRepository>();

// Register services
builder.Services.AddScoped<IWeatherAppService, WeatherAppService>();
builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<WeatherMappingProfile>(); });

var app = builder.Build();

// Apply migrations / ensure DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
    db.Database.EnsureCreated();
    var seeder = scope.ServiceProvider.GetRequiredService<SeedDb>();
    await seeder.SeedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors();

app.Run();
