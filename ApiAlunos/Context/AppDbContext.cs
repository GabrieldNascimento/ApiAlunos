using ApiAlunos.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiAlunos.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder builder) {
            builder.Entity<Student>(entity =>
            {
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Email).IsRequired().HasMaxLength(254);
                entity.Property(s => s.Age).IsRequired();

                entity.HasData(
                    new
                    {
                        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                        Name = "John Doe",
                        Email = "john.doe@email.com",
                        Age = 20
                    },
                    new
                    {
                        Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                        Name = "Jane Smith",
                        Email = "jane.smith@email.com",
                        Age = 25
                    }
                );
            });

            base.OnModelCreating(builder);
        }

    }
}
