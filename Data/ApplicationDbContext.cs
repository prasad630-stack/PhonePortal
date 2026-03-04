using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DeviceHubLite.Models;

namespace DeviceHubLite.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<InsuranceProvider> InsuranceProviders => Set<InsuranceProvider>();
        public DbSet<Device> Devices => Set<Device>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Brand>().HasIndex(b => b.Name).IsUnique();
            builder.Entity<InsuranceProvider>().HasIndex(i => i.Name).IsUnique();
            builder.Entity<Device>().HasIndex(d => d.Imei).IsUnique();

            builder.Entity<Device>()
                .HasOne(d => d.Brand)
                .WithMany()
                .HasForeignKey(d => d.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Device>()
                .HasOne(d => d.InsuranceProvider)
                .WithMany()
                .HasForeignKey(d => d.InsuranceProviderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
