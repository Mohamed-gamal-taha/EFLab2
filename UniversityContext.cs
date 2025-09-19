using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFLab2
{
    public class UniversityContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Club> Clubs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer("Server=.\\SQLSERVER;Database=UniversityDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Club>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Club>()
                .Property(c => c.Type)
                .HasConversion<string>();


            modelBuilder.Entity<Student>()
                .HasMany(s => s.Clubs)
                .WithMany(c => c.Students)
                .UsingEntity<Dictionary<string, object>>(
                    "StudentClubs",
                    j => j.HasOne<Club>().WithMany().OnDelete(DeleteBehavior.Restrict),
                    j => j.HasOne<Student>().WithMany().OnDelete(DeleteBehavior.Restrict)
                );
        }
    }

}
