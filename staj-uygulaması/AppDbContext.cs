using Microsoft.EntityFrameworkCore;
using staj_uygulamasi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Announcement> Announcements { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
}