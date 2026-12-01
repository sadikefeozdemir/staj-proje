
using Microsoft.EntityFrameworkCore;
using EgitimPortali.Core.Models;

namespace EgitimPortali.Core
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Announcement> Announcements { get; set; }

        public DbSet<ContactMessage> ContactMessages { get; set; }

        public DbSet<OrganizerUnit> OrganizerUnits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Announcement>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Title)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(a => a.Content)
                    .IsRequired();

                entity.Property(a => a.CreatedAt)
                    .IsRequired();

                entity.Property(a => a.CategoryId)
                    .IsRequired();

                entity.HasOne(a => a.Category)
                    .WithMany(c => c.Announcements)
                    .HasForeignKey(a => a.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Slug)
                    .IsRequired()
                    .HasMaxLength(160);

                entity.HasIndex(e => e.Slug)
                    .IsUnique();

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Events)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.OrganizerUnit)
                    .WithMany(o => o.Events)
                    .HasForeignKey(e => e.OrganizerUnitId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(50);
            });
            modelBuilder.Entity<OrganizerUnit>(entity =>
            {
                entity.ToTable("OrganizerUnits");

                entity.Property(o => o.Name)
                    .IsRequired()
                    .HasMaxLength(100);
            });
        }
    }
}
