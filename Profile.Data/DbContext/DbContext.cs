using Common;
using Profile.Data.Dbo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Profile.Data.DbContext;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IOptions<PostgresOptions> settings)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<ProfileDbo> Profiles { get; set; }

    public DbSet<UserToBeDeletedDbo> ToBeDeletedDbos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProfileDbo>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.OwnerUserId);
            builder.Property(e => e.DisplayName).HasMaxLength(30);
        });

        modelBuilder.Entity<UserToBeDeletedDbo>(builder =>
        {
            builder.HasKey(e => e.Id);
        });

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(
                $"Host={settings.Value.Host};Port={settings.Value.Port};Database={settings.Value.DatabaseName};Username={settings.Value.Username};Password={settings.Value.Password};");
    }
}