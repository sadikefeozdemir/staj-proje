using Microsoft.EntityFrameworkCore;
using EgitimPortali.Core.Models;

namespace EgitimPortali.Core
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasMany(c => c.Events)
                      .WithOne(e => e.Category)
                      .HasForeignKey(e => e.CategoryId);
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.ToTable("Events");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200); 

                entity.Property(e => e.Slug)
                      .IsRequired()
                      .HasMaxLength(160); 

                entity.HasIndex(e => e.Slug)
                      .IsUnique();

                entity.HasQueryFilter(e => !e.IsDeleted);
            });
        }
    }
}