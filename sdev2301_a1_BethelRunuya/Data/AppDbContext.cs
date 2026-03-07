using Microsoft.EntityFrameworkCore;
using sdev2301_a1_BethelRunuya.Entities;

namespace sdev2301_a1_BethelRunuya.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        public DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=school.db");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Code)
                .IsUnique();
        }
    }
}