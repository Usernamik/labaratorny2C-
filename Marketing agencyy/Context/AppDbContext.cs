using Marketing_agency7.Models;
using Microsoft.EntityFrameworkCore;
using Task = Marketing_agency7.Models.Task; // Додаємо цей using для уникнення конфлікту імен

namespace Marketing_agency7.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Campaign> Campaigns { get; set; } = null!;
        public DbSet<Task> Tasks { get; set; } = null!;
        public DbSet<Creative> Creatives { get; set; } = null!;
        public DbSet<Approval> Approvals { get; set; } = null!;
        public DbSet<Blocker> Blockers { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MarketingAgencyDb;Trusted_Connection=true;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Task>()
                .HasOne(t => t.Campaign)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Creative>()
                .HasOne(c => c.Campaign)
                .WithMany(c => c.Creatives)
                .HasForeignKey(c => c.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approval>()
                .HasOne(a => a.Campaign)
                .WithMany(c => c.Approvals)
                .HasForeignKey(a => a.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Blocker>()
                .HasOne(b => b.Campaign)
                .WithMany(c => c.Blockers)
                .HasForeignKey(b => b.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Campaign>()
                .HasMany(c => c.Tasks)
                .WithOne(t => t.Campaign)
                .HasForeignKey(t => t.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}