using Microsoft.EntityFrameworkCore;
using EF.Entities;

namespace EF.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SpecSNote> SpecSNote { get; set; }
        public DbSet<SNoteVersion> SNoteVersion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SpecSNote>()
                .HasOne<SNoteVersion>()
                .WithMany()
                .HasForeignKey(s => s.SNoteVersionID);
        }
    }
}