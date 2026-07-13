using Microsoft.EntityFrameworkCore;
using Properties_MediaProperties_API.Entities;

namespace Properties_MediaProperties_API.Data
{
    public class RealStateDbContext : DbContext
    {
        public RealStateDbContext(DbContextOptions<RealStateDbContext> options): base(options) { }

        public DbSet<Property> Properties => Set<Property>();
        public DbSet<PropertyMedia> PropertyMedia => Set<PropertyMedia>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Property>(entity =>
            {
                entity.ToTable("Properties");

                entity.HasKey(e => e.PropertyId);

                entity.HasIndex(e => e.ListingKey)
                    .IsUnique();

                entity.Property(e => e.ListingKey)
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<PropertyMedia>(entity =>
            {
                entity.ToTable("PropertyMedia");

                entity.HasKey(e => e.MediaId);

                entity.Property(e => e.ListingKey)
                    .HasMaxLength(100);

                entity.HasOne(e => e.Property)
                    .WithMany(p => p.Media)
                    .HasPrincipalKey(p => p.ListingKey)
                    .HasForeignKey(e => e.ListingKey)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}
