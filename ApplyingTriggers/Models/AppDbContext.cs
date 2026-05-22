using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApplyingTriggers.Models
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet <CourseDetails> CourseDetails { get; set; }
        public DbSet <Student> Students { get; set; }
        public DbSet<FeeTransaction> FeeTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Student>()
                .HasMany(s => s.FeeTransaction)
                .WithOne(f => f.Student)
                .HasForeignKey(f => f.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FeeTransaction>()
                .HasOne(f => f.Student)
                .WithMany(s => s.FeeTransaction)
                .HasForeignKey(f => f.StudentId);

            modelBuilder.Entity<FeeTransaction>()
                .Property(f => f.TransactionDate)
                .HasColumnType("date");

            modelBuilder.Entity<CourseDetails>()
                .HasMany(cd => cd.Students)
                .WithOne()
                .HasForeignKey(s => s.CourseCode)
                .OnDelete(DeleteBehavior.Cascade);
        }
      
    }
}
