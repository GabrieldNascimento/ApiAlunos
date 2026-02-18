using ApiAlunos.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ApiAlunos.Models.Enums;
namespace ApiAlunos.Context
{
    public class AppDbContext: IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder builder) {
            builder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Email).IsRequired().HasMaxLength(254);
                entity.Ignore(s => s.Age);
                entity.Property(s => s.DateOfBirth).IsRequired();
                entity.Property(s => s.StudentCourse).IsRequired();

                entity.HasData(
                     new
                     {
                         Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                         Name = "John Doe",
                         Email = "john.doe@email.com",
                         DateOfBirth = new DateTime(1998, 5, 10), // idade válida
                         StudentCourse = Course.ComputerScience
                     },
                     new
                     {
                         Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                         Name = "Jane Smith",
                         Email = "jane.smith@email.com",
                         DateOfBirth = new DateTime(2000, 8, 22),
                         StudentCourse = Course.Medicine
                     }
                );
            });

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(u => u.RefreshToken).HasMaxLength(4000).IsRequired(false);
                entity.Property(u => u.RefreshTokenExpiryTime).IsRequired(false);
            });

            base.OnModelCreating(builder);
        }

    }
}
