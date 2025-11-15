using Microsoft.EntityFrameworkCore;

namespace WeatherApplication.Api.Data
{
    public class WeatherDbContext(DbContextOptions<WeatherDbContext> options) : DbContext(options)
    {
        public DbSet<Models.Country> Countries => Set<Models.Country>();
        public DbSet<Models.City> Cities => Set<Models.City>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.Country>(country =>
            {
                country.HasKey(c => c.IsoCode);
                country.Property(c => c.IsoCode)
                      .IsRequired()
                      .HasMaxLength(2);
                country.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            modelBuilder.Entity<Models.Country>()
                .HasMany(c => c.Cities)
                .WithOne(c => c.Country!)
                .HasForeignKey(c => c.CountryIsoCode)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Models.City>(city =>
            {
                city.HasKey(c => c.Id);
                city.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                city.Property(c => c.CountryIsoCode)
                    .IsRequired();
            });
        }
    }
}
