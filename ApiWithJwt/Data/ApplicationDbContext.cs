using ApiWithJwt.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApiWithJwt.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<DiaryEntry> DiaryEntries { get; set; }
        public DbSet<HashTag> HashTags { get; set; }
        public DbSet<DiaryImage> DiaryImages { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<DiaryEntry>()
                .HasOne(e => e.User)
                .WithMany(u => u.DiaryEntries)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DiaryImage>()
                .HasOne(img => img.DiaryEntry)
                .WithMany(e => e.Images)
                .HasForeignKey(img => img.DiaryEntryId);

            builder.Entity<HashTag>()
                .HasOne(hash => hash.DiaryEntry)
                .WithMany(e => e.HashTags)
                .HasForeignKey(hash => hash.DiaryEntryId);
                
        }
    }
}
