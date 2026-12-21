using Microsoft.EntityFrameworkCore;

public class DeviceStatusContext : DbContext
{
    public DeviceStatusContext(DbContextOptions<DeviceStatusContext> options) : base(options)
    {
    }

    public DbSet<Computer> Computers => Set<Computer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Computer>()
            .Property(p => p.Name)
            .UseCollation("NOCASE");
    }
}