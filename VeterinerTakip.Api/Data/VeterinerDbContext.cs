using Microsoft.EntityFrameworkCore;
using VeterinerTakip.Api.Entities;

namespace VeterinerTakip.Api.Data;

public class VeterinerDbContext : DbContext
{
    public VeterinerDbContext(DbContextOptions<VeterinerDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<MuayeneKaydi> MuayeneKayitlari { get; set; }
    public DbSet<MusahedeNotu> MusahedeNotlari { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Veteriner" },
            new Role { Id = 2, Name = "HastaSahibi" }
        );
    }
}