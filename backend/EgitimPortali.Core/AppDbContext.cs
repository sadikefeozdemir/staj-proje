using Microsoft.EntityFrameworkCore;
using EgitimPortali.Core.Models;

namespace EgitimPortali.Core
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Announcement>().HasKey(a => a.Id);
            modelBuilder.Entity<Announcement>().Property(a => a.Title).IsRequired().HasMaxLength(150);
            modelBuilder.Entity<Announcement>().Property(a => a.Content).IsRequired();
            modelBuilder.Entity<Announcement>().Property(a => a.Category).HasMaxLength(50);
        }
    }
}