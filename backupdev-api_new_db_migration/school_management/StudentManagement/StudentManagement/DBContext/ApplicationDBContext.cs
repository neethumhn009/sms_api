using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.DBContext
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> option) : base(option)
        {

        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Class { get; set; }
        public DbSet<Division> Division { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure the one-to-many relationship between Class and Division
            builder.Entity<Division>()
           .HasOne(d => d.ClassData)           // Division has one Class
           .WithMany(c => c.Divisions)         // Class has many Divisions
           .HasForeignKey(d => d.ClassId);     // Division.ClassId is the foreign key

            // Optionally, you can specify cascade behavior
            builder.Entity<Division>()
                .HasOne(d => d.ClassData)
                .WithMany(c => c.Divisions)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete when Class is deleted

        }
    }
}
